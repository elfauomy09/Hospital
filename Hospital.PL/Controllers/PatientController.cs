using Hospital.BLL.ModelVM.Patients;
using Hospital.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PatientController : Controller
    {
        private readonly IPatientService ptientService;

        public PatientController(IPatientService patientService)
        {
            this.ptientService = patientService;
        }

        public IActionResult GetAll()
        {
            var result = ptientService.GetAll();
            if (!result.Item1)
                ViewBag.MessageError = result.Item2;

            return View(result.Item3 ?? new List<GetAllPatientVM>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreatePatientVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCreate(CreatePatientVM PatientVM)
        {
            if (!ModelState.IsValid)
                return View("Create", PatientVM);

            var result = ptientService.Create(PatientVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", PatientVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("GetAll");

            var allResult = ptientService.GetAll();
            var patient = allResult.Item3?.FirstOrDefault(p => p.Id == id);
            if (patient is null)
                return RedirectToAction("GetAll");

            var vm = new EditPatientVM
            {
                ID = patient.Id,
                UserName = patient.UserName,
                Email = patient.Email,
                Gender = patient.Gender,
                BloodType = patient.BloodType,
                BirthDate = patient.BirthDate,
                Allergies = patient.Allergies
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EditPatientVM PatientVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", PatientVM);

            var result = ptientService.Edit(PatientVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", PatientVM);
            }

            return RedirectToAction("GetAll");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string patientID)
        {
            var result = ptientService.Delete(patientID);
            if (!result.Item1)
                TempData["MessageError"] = result.Item2;

            return RedirectToAction("GetAll");
        }
    }
}