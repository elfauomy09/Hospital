using Hospital.BLL.ModelVM.Patients;
using Hospital.BLL.Service.Abstraction;
using Hospital.DAL.Entities;
using Hospital.DAL.Enum;
using Hospital.DAL.Repo.Abstraction;

namespace Hospital.BLL.Service.Implementation
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepo patientRepo;

        public PatientService(IPatientRepo patientRepo)
        {
            this.patientRepo = patientRepo;
        }

        public (bool, string?) Create(CreatePatientVM createpatientVM)
        {
            try
            {
                if (createpatientVM is null)
                    return (false, "Invalid patient data");

                if (string.IsNullOrWhiteSpace(createpatientVM.UserName))
                    return (false, "Username is required");

                if (string.IsNullOrWhiteSpace(createpatientVM.Email))
                    return (false, "Email is required");

                var checkEmail = patientRepo.GetByFilter(u => u.Email.ToLower() == createpatientVM.Email.ToLower());
                if (checkEmail.Item1 && checkEmail.Item3 is not null)
                    return (false, "Email already exists");

                if (!Enum.IsDefined(typeof(Gender), createpatientVM.Gender))
                    return (false, "Invalid gender");

                if (!Enum.IsDefined(typeof(BloodType), createpatientVM.BloodType))
                    return (false, "Invalid blood type");

                if (createpatientVM.BirthDate == default || createpatientVM.BirthDate > DateTime.Now)
                    return (false, "Invalid birth date");

                if (string.IsNullOrWhiteSpace(createpatientVM.Allergies))
                    return (false, "Allergies are required");

                var newPatient = new Patient
                {
                    ID = Guid.NewGuid().ToString(),
                    Gender = createpatientVM.Gender,
                    UserName = createpatientVM.UserName,
                    Email = createpatientVM.Email,
                    BloodType = createpatientVM.BloodType,
                    BirthDate = createpatientVM.BirthDate,
                    Allergies = createpatientVM.Allergies
                };

                return patientRepo.Create(newPatient);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<GetAllPatientVM>?) GetAll()
        {
            try
            {
                var result = patientRepo.GetAll(p => true);
                if (!result.Item1)
                    return (false, result.Item2 ?? "Error loading patients", new List<GetAllPatientVM>());

                var list = result.Item3?
                    .Select(p => new GetAllPatientVM
                    {
                        Id = p.ID,
                        CreatedOn = p.CreatedOn,
                        UserName = p.UserName,
                        Email = p.Email,
                        Gender = p.Gender,
                        BirthDate = p.BirthDate,
                        BloodType = p.BloodType,
                        Allergies = p.Allergies
                    }).ToList() ?? new List<GetAllPatientVM>();

                return (true, null, list);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllPatientVM>());
            }
        }

        public (bool, string?, EditPatientVM?) Edit(EditPatientVM editpatientVM)
        {
            try
            {
                if (editpatientVM is null)
                    return (false, "Invalid patient data", null);

                if (string.IsNullOrWhiteSpace(editpatientVM.ID))
                    return (false, "Invalid patient ID", null);

                if (string.IsNullOrWhiteSpace(editpatientVM.UserName))
                    return (false, "Username is required", null);

                if (string.IsNullOrWhiteSpace(editpatientVM.Email))
                    return (false, "Email is required", null);

                if (!Enum.IsDefined(typeof(Gender), editpatientVM.Gender))
                    return (false, "Invalid gender", null);

                if (!Enum.IsDefined(typeof(BloodType), editpatientVM.BloodType))
                    return (false, "Invalid blood type", null);

                if (editpatientVM.BirthDate == default || editpatientVM.BirthDate > DateTime.Now)
                    return (false, "Invalid birth date", null);

                if (string.IsNullOrWhiteSpace(editpatientVM.Allergies))
                    return (false, "Allergies are required", null);

                var oldPatient = patientRepo.GetByID(editpatientVM.ID);
                if (!oldPatient.Item1 || oldPatient.Item3 is null)
                    return (false, oldPatient.Item2 ?? "Patient not found", null);

                var updatedEntity = new Patient
                {
                    ID = oldPatient.Item3.ID,
                    Gender = editpatientVM.Gender,
                    UserName = editpatientVM.UserName,
                    Email = editpatientVM.Email,
                    BloodType = editpatientVM.BloodType,
                    BirthDate = editpatientVM.BirthDate,
                    Allergies = editpatientVM.Allergies
                };

                var editResult = patientRepo.Edit(updatedEntity, oldPatient.Item3.ID);
                if (!editResult.Item1)
                    return (false, editResult.Item2, null);

                return (true, null, editpatientVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, PatientVM?) Delete(string PatientID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(PatientID))
                    return (false, "Invalid patient ID", null);

                var existing = patientRepo.GetByID(PatientID);
                if (!existing.Item1 || existing.Item3 is null)
                    return (false, existing.Item2 ?? "Patient not found", null);

                var deletedVm = new PatientVM
                {
                    Gender = existing.Item3.Gender,
                    UserName = existing.Item3.UserName,
                    Email = existing.Item3.Email,
                    BloodType = existing.Item3.BloodType,
                    BirthDate = existing.Item3.BirthDate,
                    Allergies = existing.Item3.Allergies
                };

                var delResult = patientRepo.Delete(PatientID);
                if (!delResult.Item1)
                    return (false, delResult.Item2, null);

                return (true, null, deletedVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, PatientVM?) Save(PatientVM patientVM)
        {
            return (false, "Not implemented", null);
        }
    }
}