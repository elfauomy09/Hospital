
using Hospital.DAL.Entities;
using Hospital.DAL.Repo.Abstraction;
using System.Linq.Expressions;

namespace Hospital.DAL.Repo.Implementation
{
    public class PatientRepo : IPatientRepo
    {
        private readonly HospitalDbContext Db;

        public PatientRepo(HospitalDbContext Db)
        {
            this.Db = Db;
        }

        public (bool, string?) Create(Patient patient)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(patient.ID))
                    patient.ID = Guid.NewGuid().ToString();

                Db.Patients.Add(patient);
                var saved = Db.SaveChanges();

                if (saved > 0)
                    return (true, null);

                return (false, "Patient Not Added in DB");
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public (bool, string?) Delete(string PatientID)
        {
            try
            {
                var patient = Db.Patients.FirstOrDefault(p => p.ID == PatientID);
                if (patient is null)
                    return (false, "Patient is not Found in DB");

                Db.Patients.Remove(patient);
                Db.SaveChanges();
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public (bool, string?) Edit(Patient newPatient, string oldPatientID)
        {
            try
            {
                var oldPatient = Db.Patients.FirstOrDefault(a => a.ID == oldPatientID);
                if (oldPatient is null)
                    return (false, "There is no patient in DB");

                oldPatient.UserName = newPatient.UserName;
                oldPatient.Email = newPatient.Email;
                oldPatient.BirthDate = newPatient.BirthDate;
                oldPatient.BloodType = newPatient.BloodType;
                oldPatient.Allergies = newPatient.Allergies;
                oldPatient.Gender = newPatient.Gender;

                Db.SaveChanges();
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public (bool, string?, List<Patient>?) GetAll(Expression<Func<Patient, bool>> filter)
        {
            try
            {
                var result = Db.Patients.Where(filter).ToList();
                return (true, null, result);
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message, new List<Patient>());
            }
        }

        public (bool, string?, Patient?) GetByFilter(Expression<Func<Patient, bool>> filter)
        {
            try
            {
                var result = Db.Patients.Where(filter).FirstOrDefault();
                if (result is null)
                    return (false, "There is no Data", null);

                return (true, null, result);
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message, null);
            }
        }

        public (bool, string?, Patient?) GetByID(string PatientID)
        {
            try
            {
                var patient = Db.Patients.FirstOrDefault(u => u.ID == PatientID);
                if (patient is null)
                    return (false, "Patient is not Found in DB", null);

                return (true, null, patient);
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message, null);
            }
        }
    }
}