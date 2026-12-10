using Hospital.BLL.ModelVM.Doctor;
using Hospital.BLL.ModelVM.Patients;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{

    public class DoctorController : Controller
    {

        private IDoctorService doctorService;
        public DoctorController(IDoctorService doctorService)
        {
            this.doctorService = doctorService;
        }

        public IActionResult GetAll()
        {
            var result = doctorService.GetAll();
            if (!result.Item1)
                ViewBag.MessageError = result.Item2;

            return View(result.Item3 ?? new List<GetAllVM>());
        }

        [HttpGet]
        public IActionResult Creat()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCreate(CreatDoctorVM creatDoctorVM)
        {
            if (!ModelState.IsValid)
                return View("Create", creatDoctorVM);

            var result = doctorService.Creat(creatDoctorVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", creatDoctorVM);
            }

            return RedirectToAction("GetAll");
        }

        public IActionResult Edit(string DoctorId)
        {
            if (string.IsNullOrWhiteSpace( DoctorId))
                return RedirectToAction("GetAll");

            var allResult = doctorService.GetAll();
            var doctor = allResult.Item3?.FirstOrDefault(p => p.DoctorId == DoctorId);
            if (doctor is null)
                return RedirectToAction("GetAll");

            var vm = new EditDoctorVM
            {
                DoctorId = doctor.DoctorId,
                Specialization = doctor.Specialization,
                LicenseNumber = doctor.LicenseNumber,
                Price = doctor.Price,

            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EditDoctorVM editDoctorVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", editDoctorVM);

            var result = doctorService.Edit(editDoctorVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", editDoctorVM);
            }

            return RedirectToAction("GetAll");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string DoctorId)
        {
            var result = doctorService.Delete(DoctorId);
            if (!result.Item1)
                TempData["MessageError"] = result.Item2;

            return RedirectToAction("GetAll");
        }
    }

}

