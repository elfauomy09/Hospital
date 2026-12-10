using Hospital.BLL.ModelVM.Doctor;
using Hospital.BLL.ModelVM.Doctorschedule;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    public class DoctorScheduleController : Controller
    {
        private IDoctorScheduleService doctorscheduleservice;

        public DoctorScheduleController(IDoctorScheduleService doctorscheduleservice)
        {
                this.doctorscheduleservice= doctorscheduleservice;
        }
        public IActionResult GetAll()
        {
            var result = doctorscheduleservice.GetAll();
            if (!result.Item1)
                ViewBag.MessageError = result.Item2;

            return View(result.Item3 ?? new List<GetallScheduleVm>());
        }
        [HttpGet]
        public IActionResult Creat()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveCreate(CreatScheduleVM creatScheduleVM)
        {
            if (!ModelState.IsValid)
                return View("Create", creatScheduleVM);

            var result = doctorscheduleservice.Creat(creatScheduleVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", creatScheduleVM);
            }

            return RedirectToAction("GetAll");
        }
        public IActionResult Edit(string DoctorScheduleId)
        {
            if (string.IsNullOrWhiteSpace(DoctorScheduleId))
                return RedirectToAction("GetAll");

            var allResult = doctorscheduleservice.GetAll();
            var schedul = allResult.Item3?.FirstOrDefault(p => p.DoctorScheduleId == DoctorScheduleId);
            if (schedul is null)
                return RedirectToAction("GetAll");

            var vm = new EditeScheduleVM
            {
                 DoctorScheduleId  = schedul.DoctorScheduleId,
                DayOfWeek = schedul.DayOfWeek,
                StartTime = schedul.StartTime,
                EndTime = schedul.EndTime,

            };

            return View(vm);
        }
        [HttpPost] 
        public IActionResult SaveEdit(EditeScheduleVM editeScheduleVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", editeScheduleVM);

            var result = doctorscheduleservice.Edit(editeScheduleVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", editeScheduleVM);
            }

            return RedirectToAction("GetAll");
        }
        [HttpPost]
       
        public IActionResult Delete(string DoctorScheduleId)
        {
            var result = doctorscheduleservice.Delete(DoctorScheduleId);
            if (!result.Item1)
                TempData["MessageError"] = result.Item2;

            return RedirectToAction("GetAll");
        }
    }
}
