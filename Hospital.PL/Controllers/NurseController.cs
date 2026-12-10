using Hospital.BLL.ModelVM.Nurse;
using Hospital.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    public class NurseController : Controller
    {
        private readonly INurseService _nurseService;

        public NurseController(INurseService nurseService)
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
        public IActionResult Create()
        {
            return View(new CreateNurseVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCreate(CreateNurseVM nurseVM)
        {
            if (!ModelState.IsValid)
                return View("Create", nurseVM);

            var result = _nurseService.Create(nurseVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", nurseVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult Edit(string id)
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
        public IActionResult SaveEdit(EditNurseVM nurseVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", nurseVM);

            var result = _nurseService.Edit(nurseVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", nurseVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                var result = _nurseService.Delete(id);
                if (!result.Item1)
                    ViewBag.MessageError = result.Item2;
            }

            return RedirectToAction("GetAll");
        }
    }
}