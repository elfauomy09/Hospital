using Hospital.BLL.ModelVM.Prescription;
using Hospital.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    public class PrescriptionController : Controller
    {
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _prescriptionService.GetAll();
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View(new List<GetAllPrescriptionVM>());
            }

            return View(result.Item3);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreatePrescriptionVM { IssuedDate = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCreate(CreatePrescriptionVM prescriptionVM)
        {
            if (!ModelState.IsValid)
                return View("Create", prescriptionVM);

            var result = _prescriptionService.Create(prescriptionVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", prescriptionVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
                return RedirectToAction("GetAll");

            var allResult = _prescriptionService.GetAll();
            var prescription = allResult.Item3?.FirstOrDefault(p => p.PrescriptionId == id);
            if (prescription is null)
                return RedirectToAction("GetAll");

            var vm = new EditPrescriptionVM
            {
                PrescriptionId = prescription.PrescriptionId,
                IssuedDate = prescription.IssuedDate,
                Status = prescription.Status,
                Instructions = prescription.Instructions,
                MedicalRecordId = prescription.MedicalRecordId,
                PatientId = prescription.PatientId
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EditPrescriptionVM prescriptionVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", prescriptionVM);

            var result = _prescriptionService.Edit(prescriptionVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", prescriptionVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                var result = _prescriptionService.Delete(id);
                if (!result.Item1)
                    ViewBag.MessageError = result.Item2;
            }

            return RedirectToAction("GetAll");
        }
    }
}