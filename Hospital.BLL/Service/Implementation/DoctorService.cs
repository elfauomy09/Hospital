

using Hospital.BLL.ModelVM.Doctor;

namespace Hospital.BLL.Service.Implementation
{
    public class DoctorService : IDoctorService
    {
        private IDoctorRepo doctorrepo;
        public DoctorService(IDoctorRepo doctorrepo)
        {
            this.doctorrepo = doctorrepo;
        }
        public (bool, string) Creat(CreatDoctorVM creatDoctorVM)
        {
		
			try
			{
                var check_doctor = doctorrepo.GetAll(a => a.LicenseNumber.ToLower() == creatDoctorVM.LicenseNumber.ToLower());

                if (!check_doctor.Item1)
                    return (true, "doctor must be unique");

                Doctor doctor = new Doctor(creatDoctorVM.LicenseNumber, creatDoctorVM.Specialization, creatDoctorVM.Price);
                
                var result= doctorrepo.Create(doctor);
                return result;

            }
			catch (Exception ex)
			{

                return (true, ex.Message);
			}
        }

        public (bool, string?, DoctorVM?) Delete(string DoctorId)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(DoctorId))
                    return (false, "Invalid Doctor ID", null);
                var result = doctorrepo.GetAll(u => u.DoctorId == DoctorId);

                if (result.Item3 == null || !result.Item3.Any())
                    return (false, "Doctor Not Found", null);

                var doctor = result.Item3.FirstOrDefault();

                var deletedDoctor = new DoctorVM
                {
                    Specialization = doctor.Specialization,
                    LicenseNumber = doctor.LicenseNumber,
                    Price = doctor.Price
                };
                doctorrepo.Delete(DoctorId);

                return (true, null, deletedDoctor);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, EditDoctorVM?) Edit(EditDoctorVM editDoctor)
        {
            try
            {
                
                if (editDoctor == null)
                    return (false, "Invalid Data", null);

               
                if (string.IsNullOrWhiteSpace(editDoctor.DoctorId))
                    return (false, "Invalid Doctor ID", null);

                
                var result = doctorrepo.GetAll(u => u.DoctorId == editDoctor.DoctorId);

                if (result.Item3 == null || !result.Item3.Any())
                    return (false, "Doctor Not Found", null);

                var newDoctor =  new Doctor( editDoctor.LicenseNumber, editDoctor.Specialization, editDoctor.Price);


                var updateResult = doctorrepo.Edite(newDoctor, editDoctor.DoctorId);

                if (updateResult.Item1)
                    return (false, updateResult.Item2, null);

                return (true, null, editDoctor);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }

        }

        public (bool, string?, List<GetAllVM>?) GetAll()
        {
            try
            {
                var result = doctorrepo.GetAll(u => true);

                if (!result.Item1)
                    return (false, result.Item2 ?? "No doctor found", new List<GetAllVM>());

                var getalldoctor = result.Item3?.Select(u => new GetAllVM
                { LicenseNumber = u.LicenseNumber, Specialization = u.Specialization, Price = u.Price }).ToList() ?? new List<GetAllVM>();

                return (true, null, getalldoctor);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllVM>());
            }
        }
    }
}
