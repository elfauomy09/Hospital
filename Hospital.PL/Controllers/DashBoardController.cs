using System.Globalization;
using Hospital.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashBoardController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly UserManager<User> _userManager;

        public DashBoardController(IPatientService patientService, UserManager<User> userManager)
        {
            _patientService = patientService;
            _userManager = userManager;
        }

        private async Task SetUserViewData()
        {
            var user = await _userManager.GetUserAsync(User);
            var fullName = !string.IsNullOrWhiteSpace(user?.FullName)
                ? user.FullName
                : (user?.UserName ?? User.Identity?.Name ?? "Admin");

            var roles = user != null ? await _userManager.GetRolesAsync(user) : Array.Empty<string>();
            var role = roles.FirstOrDefault() ?? user?.Role.ToString() ?? "Admin";

            var initials = string.Concat(
                fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                        .Take(2)
                        .Select(s => char.ToUpperInvariant(s[0]))
            );

            ViewData["FullName"] = fullName;
            ViewData["UserName"] = fullName;
            ViewData["UserRole"] = role;
            ViewData["UserInitials"] = string.IsNullOrEmpty(initials) ? "A" : initials;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Dashboard";
            ViewData["Page"] = "dashboard";
            await SetUserViewData();
            return View("DashBoard");
        }

        [HttpGet("/dashboard/stats")]
        public IActionResult GetStats()
        {
            var patientsResult = _patientService.GetAll();
            var totalPatients = patientsResult.Item3?.Count ?? 0;

            return Json(new
            {
                totalPatients = totalPatients,
                todaysAppointments = 0,
                activeDoctors = 0,
                revenueThisMonth = 0
            });
        }

        [HttpGet("/dashboard/patients-by-day")]
        public IActionResult GetPatientsByDay()
        {
            var patients = _patientService.GetAll().Item3 ?? new();
            var today = DateTime.Today;

            var days = Enumerable.Range(-6, 7).Select(offset =>
            {
                var date = today.AddDays(offset);
                var count = patients.Count(p => p.CreatedOn.Date == date);

                return new
                {
                    label = date.ToString("ddd", CultureInfo.InvariantCulture),
                    value = count
                };
            }).ToList();

            return Json(days);
        }

        [HttpGet("/dashboard/activity")]
        public IActionResult GetActivity()
        {
            var patients = _patientService.GetAll().Item3 ?? new();

            var activities = patients
                .OrderByDescending(p => p.CreatedOn)
                .Take(5)
                .Select(p =>
                {
                    var displayName = !string.IsNullOrWhiteSpace(p.UserName)
                        ? p.UserName
                        : p.UserName;

                    return new
                    {
                        message = $"Patient {displayName} registered",
                        time = p.CreatedOn
                    };
                })
                .ToList();

            return Json(activities);
        }
    }
}