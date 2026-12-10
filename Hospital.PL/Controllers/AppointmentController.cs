
using Hospital.BLL.ModelVM.Appointments;
using Hospital.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AppointmentController : Controller
    {
        private readonly IAppointmentService appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            this.appointmentService = appointmentService;
        }

        public IActionResult GetAll()
        {
            var result = appointmentService.GetAll();

            if (!result.Item1)
                ViewBag.MessageError = result.Item2;

            return View(result.Item3 ?? new List<GetAllAppointmentVM>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateAppointmentVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCreate(CreateAppointmentVM appointmentVM)
        {
            if (!ModelState.IsValid)
                return View("Create", appointmentVM);

            var result = appointmentService.Create(appointmentVM);

            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", appointmentVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
                return RedirectToAction("GetAll");

            var allResult = appointmentService.GetAll();

            var appointment = allResult.Item3?
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appointment is null)
                return RedirectToAction("GetAll");

            var vm = new EditAppointmentVM
            {
                AppointmentId = appointment.AppointmentId,
                AppointmentDate = appointment.AppointmentDate,
                StartTime = appointment.StartTime,
                EndTime = appointment.EndTime,
                Status = appointment.Status,
                PatientId = null,
                DoctorId = null
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EditAppointmentVM appointmentVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", appointmentVM);

            var result = appointmentService.Edit(appointmentVM);

            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", appointmentVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string appointmentID)
        {
            var result = appointmentService.Delete(appointmentID);

            if (!result.Item1)
                TempData["MessageError"] = result.Item2;

            return RedirectToAction("GetAll");
        }
    }
}
