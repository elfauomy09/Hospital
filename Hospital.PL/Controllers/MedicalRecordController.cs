
using Hospital.BLL.ModelVM.MedicalRecords;
using Hospital.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MedicalRecordController : Controller
    {
        private readonly IMedicalRecordService medicalRecordService;

        public MedicalRecordController(IMedicalRecordService medicalRecordService)
        {
            this.medicalRecordService = medicalRecordService;
        }

        public IActionResult GetAll()
        {
            var result = medicalRecordService.GetAll();

            if (!result.Item1)
                ViewBag.MessageError = result.Item2;

            return View(result.Item3 ?? new List<GetAllMedicalRecordVM>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateMedicalRecordVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCreate(CreateMedicalRecordVM medicalRecordVM)
        {
            if (!ModelState.IsValid)
                return View("Create", medicalRecordVM);

            var result = medicalRecordService.Create(medicalRecordVM);

            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", medicalRecordVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
                return RedirectToAction("GetAll");

            var allResult = medicalRecordService.GetAll();

            var record = allResult.Item3?
                .FirstOrDefault(r => r.MedicalRecordId == id);

            if (record is null)
                return RedirectToAction("GetAll");

            var vm = new EditMedicalRecordVM
            {
                MedicalRecordId = record.MedicalRecordId,
                AppointmentId = record.AppointmentId,
                DoctorId = record.DoctorId,
                Diagnosis = record.Diagnosis,
                Symptoms = null,
                TreatmentPlan = null,
                NurseId = null
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EditMedicalRecordVM medicalRecordVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", medicalRecordVM);

            var result = medicalRecordService.Edit(medicalRecordVM);

            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", medicalRecordVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string recordID)
        {
            var result = medicalRecordService.Delete(recordID);

            if (!result.Item1)
                TempData["MessageError"] = result.Item2;

            return RedirectToAction("GetAll");
        }
    }
}
