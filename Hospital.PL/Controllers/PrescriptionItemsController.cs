using Hospital.BLL.ModelVM.Medication;
using Hospital.BLL.ModelVM.Prescription;
using Hospital.BLL.ModelVM.PrescriptionItem;
using Hospital.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital.PL.Controllers
{
    public class PrescriptionItemsController : Controller
    {
        private readonly IPrescriptionService _prescriptionService;
        private readonly IPrescriptionItemService _prescriptionItemService;
        private readonly IMedicationService _medicationService;

        public PrescriptionItemsController(
            IPrescriptionService prescriptionService,
            IPrescriptionItemService prescriptionItemService,
            IMedicationService medicationService)
        {
            _prescriptionService = prescriptionService;
            _prescriptionItemService = prescriptionItemService;
            _medicationService = medicationService;
        }

        // Items of one prescription (this is the page the "Items" button in Prescription/GetAll opens)
        [HttpGet]
        public IActionResult Index(int prescriptionId)
        {
            if (prescriptionId <= 0)
                return RedirectToAction("GetAll", "Prescription");

            var allResult = _prescriptionService.GetAll();
            var prescription = allResult.Item3?.FirstOrDefault(p => p.PrescriptionId == prescriptionId);
            if (prescription is null)
                return RedirectToAction("GetAll", "Prescription");

            if (TempData["MessageError"] is string errorMsg)
                ViewBag.MessageError = errorMsg;

            var itemsResult = _prescriptionItemService.GetAll();
            ViewBag.Items = itemsResult.Item3?
                .Where(i => i.PrescriptionId == prescriptionId)
                .ToList() ?? new List<GetAllPrescriptionItemVM>();

            ViewBag.PrescriptionId = prescriptionId;
            return View(prescription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int prescriptionId, string status)
        {
            if (prescriptionId <= 0)
                return RedirectToAction("GetAll", "Prescription");

            var allResult = _prescriptionService.GetAll();
            var prescription = allResult.Item3?.FirstOrDefault(p => p.PrescriptionId == prescriptionId);
            if (prescription is null)
                return RedirectToAction("GetAll", "Prescription");

            var vm = new EditPrescriptionVM
            {
                PrescriptionId = prescription.PrescriptionId,
                IssuedDate = prescription.IssuedDate,
                Status = status,
                Instructions = prescription.Instructions,
                PatientId = prescription.PatientId
            };

            var result = _prescriptionService.Edit(vm);
            if (!result.Item1)
                TempData["MessageError"] = result.Item2;

            return RedirectToAction("Index", new { prescriptionId });
        }

        [HttpGet]
        public IActionResult Create(int prescriptionId)
        {
            if (prescriptionId <= 0)
                return RedirectToAction("GetAll", "Prescription");

            var allResult = _prescriptionService.GetAll();
            if (allResult.Item3?.Any(p => p.PrescriptionId == prescriptionId) != true)
                return RedirectToAction("GetAll", "Prescription");

            LoadMedications();
            return View(new CreatePrescriptionItemVM { PrescriptionId = prescriptionId, Quantity = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCreate(CreatePrescriptionItemVM itemVM)
        {
            if (!ModelState.IsValid)
            {
                LoadMedications();
                return View("Create", itemVM);
            }

            var result = _prescriptionItemService.Create(itemVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                LoadMedications();
                return View("Create", itemVM);
            }

            return RedirectToAction("Index", new { prescriptionId = itemVM.PrescriptionId });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
                return RedirectToAction("GetAll", "Prescription");

            var allResult = _prescriptionItemService.GetAll();
            var item = allResult.Item3?.FirstOrDefault(i => i.PrescriptionItemId == id);
            if (item is null)
                return RedirectToAction("GetAll", "Prescription");

            var vm = new EditPrescriptionItemVM
            {
                PrescriptionItemId = item.PrescriptionItemId,
                PrescriptionId = item.PrescriptionId,
                Frequency = item.Frequency,
                Quantity = item.Quantity,
                Duration = item.Duration
            };

            ViewBag.MedicationName = item.MedicationName;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EditPrescriptionItemVM itemVM)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.MedicationName = GetMedicationName(itemVM.PrescriptionItemId);
                return View("Edit", itemVM);
            }

            var result = _prescriptionItemService.Edit(itemVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                ViewBag.MedicationName = GetMedicationName(itemVM.PrescriptionItemId);
                return View("Edit", itemVM);
            }

            return RedirectToAction("Index", new { prescriptionId = itemVM.PrescriptionId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, int prescriptionId)
        {
            if (id > 0)
            {
                var result = _prescriptionItemService.Delete(id);
                if (!result.Item1)
                    TempData["MessageError"] = result.Item2;
            }

            return RedirectToAction("Index", new { prescriptionId });
        }

        private void LoadMedications()
        {
            var medications = _medicationService.GetAll().Item3 ?? new List<GetAllMedicationVM>();
            ViewBag.Medications = medications
                .Select(m => new SelectListItem
                {
                    Value = m.MedicationId.ToString(),
                    Text = $"{m.Name} (Stock: {m.StockQuantity})"
                })
                .ToList();
        }

        private string? GetMedicationName(int prescriptionItemId)
        {
            return _prescriptionItemService.GetAll().Item3?
                .FirstOrDefault(i => i.PrescriptionItemId == prescriptionItemId)?
                .MedicationName;
        }
    }
}
