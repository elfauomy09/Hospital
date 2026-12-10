using Hospital.BLL.ModelVM.Nurse;
using Hospital.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    public class NurseShiftController : Controller
    {
        private readonly INurseService _nurseService;

        public NurseShiftController(INurseService nurseService)
        {
            _nurseService = nurseService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _nurseService.GetAll();
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View(new List<GetAllNurseVM>());
            }

            return View(result.Item3);
        }

        [HttpGet]
        public IActionResult AssignShift(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("GetAll");

            var allResult = _nurseService.GetAll();
            var nurse = allResult.Item3?.FirstOrDefault(n => n.NurseId == id);
            if (nurse is null)
                return RedirectToAction("GetAll");

            var vm = new EditNurseVM
            {
                NurseId = nurse.NurseId,
                Shift = nurse.Shift ?? string.Empty,
                Department = nurse.Department ?? string.Empty,
                LicenseNumber = nurse.LicenseNumber ?? string.Empty
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAssignShift(EditNurseVM nurseVM)
        {
            if (!ModelState.IsValid)
                return View("AssignShift", nurseVM);

            var result = _nurseService.Edit(nurseVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("AssignShift", nurseVM);
            }

            return RedirectToAction("GetAll");
        }
    }
}