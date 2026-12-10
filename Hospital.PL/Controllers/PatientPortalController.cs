using Hospital.BLL.ModelVM.Patients;
using Hospital.DAL.DataBase;
using Hospital.DAL.Entities;
using Hospital.DAL.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hospital.PL.Controllers
{
    [Authorize(Roles = "Patient")]
    public class PatientPortalController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly HospitalDbContext _context;

        public PatientPortalController(
            IPatientService patientService,
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            HospitalDbContext context)
        {
            _patientService = patientService;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        private async Task<User?> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(User);
        }

        private async Task<GetAllPatientVM?> GetCurrentPatientVmAsync(User? currentUser)
        {
            if (currentUser is null)
                return null;

            var allPatients = _patientService.GetAll().Item3;
            return allPatients?.FirstOrDefault(p =>
                p.Id == currentUser.Id ||
                (!string.IsNullOrEmpty(currentUser.Email) && p.Email == currentUser.Email));
        }

        private async Task<string?> ResolvePatientEntityIdAsync(User currentUser, GetAllPatientVM? patientVm)
        {
            var patientEntity = await _context.Patients.FirstOrDefaultAsync(p =>
                p.UserID == currentUser.Id ||
                p.ID == currentUser.Id ||
                (patientVm != null && p.ID == patientVm.Id) ||
                (!string.IsNullOrEmpty(currentUser.Email) && p.Email == currentUser.Email));

            return patientEntity?.ID ?? patientVm?.Id;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await GetCurrentUserAsync();
            var patient = await GetCurrentPatientVmAsync(currentUser);

            ViewBag.FullName = patient?.UserName ?? currentUser?.UserName ?? User?.Identity?.Name ?? "";
            ViewBag.Email = patient?.Email ?? currentUser?.Email ?? "";
            ViewBag.BloodType = patient?.BloodType.ToString() ?? "";
            ViewBag.Allergies = patient?.Allergies ?? "";
            ViewBag.BirthDate = (patient != null && patient.BirthDate != default)
                ? patient.BirthDate.ToString("yyyy-MM-dd")
                : "";
            ViewBag.Gender = patient?.Gender.ToString() ?? "";

            var doctors = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.DoctorSchedules)
                .ToListAsync();

            ViewBag.DoctorsCount = doctors.Count;

            return View(doctors);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(
            string FullName,
            string Email,
            string BloodType,
            string Allergies,
            DateTime? BirthDate,
            string genderValue)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser is null)
                return RedirectToAction("Login", "Account");

            var patient = await GetCurrentPatientVmAsync(currentUser);
            if (patient is null)
            {
                TempData["ErrorMessage"] = "No patient profile linked to your account was found.";
                return RedirectToAction(nameof(Index));
            }

            var hasBlood = Enum.TryParse<BloodType>(BloodType, true, out var parsedBloodType);
            var hasGender = Enum.TryParse<Gender>(genderValue, true, out var parsedGender);

            var vm = new EditPatientVM
            {
                ID = patient.Id,
                UserName = string.IsNullOrWhiteSpace(FullName) ? patient.UserName : FullName.Trim(),
                Email = string.IsNullOrWhiteSpace(Email) ? patient.Email : Email.Trim(),
                BloodType = hasBlood ? parsedBloodType : patient.BloodType,
                Allergies = string.IsNullOrWhiteSpace(Allergies) ? (patient.Allergies ?? "None") : Allergies.Trim(),
                BirthDate = (BirthDate.HasValue && BirthDate.Value != default) ? BirthDate.Value : patient.BirthDate,
                Gender = hasGender ? parsedGender : patient.Gender
            };

            var result = _patientService.Edit(vm);
            if (!result.Item1)
            {
                TempData["ErrorMessage"] = result.Item2 ?? "Failed to update profile.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrWhiteSpace(Email) && Email.Trim() != currentUser.Email)
            {
                await _userManager.SetEmailAsync(currentUser, Email.Trim());
                await _userManager.SetUserNameAsync(currentUser, Email.Trim());
                await _userManager.UpdateAsync(currentUser);
            }

            TempData["SuccessMessage"] = "Your profile has been updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMyAccount()
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser is null)
                return RedirectToAction("Login", "Account");

            var patient = await GetCurrentPatientVmAsync(currentUser);
            if (patient != null)
            {
                var deleteResult = _patientService.Delete(patient.Id);
                if (!deleteResult.Item1)
                {
                    TempData["ErrorMessage"] = deleteResult.Item2 ?? "Failed to delete patient profile.";
                    return RedirectToAction(nameof(Index));
                }
            }

            await _signInManager.SignOutAsync();
            await _userManager.DeleteAsync(currentUser);

            return RedirectToAction("Login", "Account");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(string doctorId, string scheduleId)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser is null)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(doctorId) || string.IsNullOrWhiteSpace(scheduleId))
            {
                TempData["ErrorMessage"] = "Please select a valid doctor and time slot.";
                return RedirectToAction(nameof(Index));
            }

            var patientVm = await GetCurrentPatientVmAsync(currentUser);
            var patientId = await ResolvePatientEntityIdAsync(currentUser, patientVm);
            if (string.IsNullOrWhiteSpace(patientId))
            {
                TempData["ErrorMessage"] = "No patient profile linked to your account was found.";
                return RedirectToAction(nameof(Index));
            }

            var schedule = await _context.DoctorSchedule
                          .FirstOrDefaultAsync(s => s.DoctorScheduleId == scheduleId && s.DoctorId == doctorId);

            if (schedule is null)
            {
                TempData["ErrorMessage"] = "Selected schedule slot was not found.";
                return RedirectToAction(nameof(Index));
            }

            var targetDay = (System.DayOfWeek)(int)schedule.DayOfWeek;
            var today = DateTime.Today;
            var daysAhead = ((int)targetDay - (int)today.DayOfWeek + 7) % 7;
            var appointmentDate = today.AddDays(daysAhead);

            var startDateTime = appointmentDate.Add(schedule.StartTime.ToTimeSpan());
            var endDateTime = appointmentDate.Add(schedule.EndTime.ToTimeSpan());

            var appointment = new Appointment
            {
                DoctorId = doctorId,
                PatientId = patientId,
                AppointmentDate = appointmentDate,
                StartTime = startDateTime,
                EndTime = endDateTime,
                Status = "Pending"
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your appointment has been booked and saved successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> MyProfile()
        {
            var currentUser = await GetCurrentUserAsync();
            var patient = await GetCurrentPatientVmAsync(currentUser);
            if (patient is null)
                return NotFound("No patient profile linked to your account was found.");

            return View(patient);
        }
    }
}