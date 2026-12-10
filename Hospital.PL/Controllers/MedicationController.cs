using Hospital.BLL.ModelVM.Medication;
using Hospital.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    public class MedicationController : Controller
    {
        private readonly IMedicationService _medicationService;

        public MedicationController(IMedicationService medicationService)
        {
            _medicationService = medicationService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            if (TempData["MessageError"] is string errorMsg)
                ViewBag.MessageError = errorMsg;

            var result = _medicationService.GetAll();
            if (!result.Item1)
            {
                if (ViewBag.MessageError == null)
                    ViewBag.MessageError = result.Item2;
                return View(new List<GetAllMedicationVM>());
            }

            return View(result.Item3);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateMedicationVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCreate(CreateMedicationVM medicationVM)
        {
            if (!ModelState.IsValid)
                return View("Create", medicationVM);

            var result = _medicationService.Create(medicationVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", medicationVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
                return RedirectToAction("GetAll");

            var allResult = _medicationService.GetAll();
            var medication = allResult.Item3?.FirstOrDefault(m => m.MedicationId == id);
            if (medication is null)
                return RedirectToAction("GetAll");

            var vm = new EditMedicationVM
            {
                MedicationId = medication.MedicationId,
                Name = medication.Name,
                StockQuantity = medication.StockQuantity,
                UnitPrice = medication.UnitPrice,
                ExpiryDate = medication.ExpiryDate
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EditMedicationVM medicationVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", medicationVM);

            var result = _medicationService.Edit(medicationVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", medicationVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (id > 0)
            {
                var result = _medicationService.Delete(id);
                if (!result.Item1)
                    TempData["MessageError"] = result.Item2;
            }

            return RedirectToAction("GetAll");
        }
    }
}
