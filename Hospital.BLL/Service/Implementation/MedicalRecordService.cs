
namespace Hospital.BLL.Service.Implementation
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IMedicalRecordRepo medicalRecordRepo;

        public MedicalRecordService(IMedicalRecordRepo medicalRecordRepo)
        {
            this.medicalRecordRepo = medicalRecordRepo;
        }

        public (bool, string?) Create(CreateMedicalRecordVM createRecordVM)
        {
            try
            {
                if (createRecordVM is null)
                    return (false, "Invalid medical record data");

                if (string.IsNullOrWhiteSpace(createRecordVM.Diagnosis))
                    return (false, "Diagnosis is required");

                var newRecord = new Medicsirecords 
                {
                    Diagnosis = createRecordVM.Diagnosis,
                    TreatmentPlan = createRecordVM.TreatmentPlan,
                    PatientId = createRecordVM.PatientId,
                    DoctorId = createRecordVM.DoctorId 
                };

                medicalRecordRepo.Create(newRecord);
                return (false, null);
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool, string?, MedicalRecordVM?) Delete(string RecordID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RecordID))
                    return (false, "Invalid record ID", null);

                int id = int.Parse(RecordID);
                var result = medicalRecordRepo.GetById(id);

                if (result.Item3 is null)
                    return (false, "Medical record not found", null);

                var deletedRecordVm = new MedicalRecordVM
                {
                    Id = result.Item3.ID, 
                    Diagnosis = result.Item3.Diagnosis,
                    TreatmentPlan = result.Item3.TreatmentPlan,
                    PatientId = result.Item3.PatientId
                };

                medicalRecordRepo.Delete(id);
                return (true, null, deletedRecordVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, EditMedicalRecordVM?) Edit(EditMedicalRecordVM editRecordVM)
        {
            try
            {
                if (editRecordVM is null)
                    return (false, "Invalid medical record data", null);

                if (string.IsNullOrWhiteSpace(editRecordVM.Diagnosis))
                    return (false, "Diagnosis is required", null);

                int id = int.Parse(editRecordVM.Id);
                var oldRecord = medicalRecordRepo.GetById(id);

                if (oldRecord.Item3 is null)
                    return (false, "Medical record not found", null);

                var newEditRecord = new Medicsirecords
                {
                    Diagnosis = editRecordVM.Diagnosis,
                    TreatmentPlan = editRecordVM.TreatmentPlan,
                    PatientId = editRecordVM.PatientId
                };

                medicalRecordRepo.Edit(newEditRecord, oldRecord.Item3.ID);
                return (true, null, editRecordVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<GetAllMedicalRecordVM>?) GetAll()
        {
            try
            {
                var result = medicalRecordRepo.GetAll(r => true);

                if (result.Item1)
                    return (false, result.Item2 ?? "No records found", new List<GetAllMedicalRecordVM>());

                var getAllRecordVm = result.Item3?
                    .Select(r => new GetAllMedicalRecordVM
                    {
                        Id = r.ID,
                        Diagnosis = r.Diagnosis,
                        TreatmentPlan = r.TreatmentPlan,
                        PatientId = r.PatientId
                    })
                    .ToList() ?? new List<GetAllMedicalRecordVM>();

                return (true, null, getAllRecordVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllMedicalRecordVM>());
            }
        }

        public (bool, string?, MedicalRecordVM?) Save(MedicalRecordVM recordVM)
        {
            try
            {
                if (recordVM is null)
                    return (false, "Invalid medical record data", new MedicalRecordVM());

                if (string.IsNullOrWhiteSpace(recordVM.Diagnosis))
                    return (false, "Diagnosis is required", new MedicalRecordVM());

                var existingRecord = medicalRecordRepo.GetById(recordVM.Id);

                if (existingRecord.Item3 is not null)
                {
                    var updatedRecord = new Medicsirecords
                    {
                        Diagnosis = recordVM.Diagnosis,
                        TreatmentPlan = recordVM.TreatmentPlan,
                        PatientId = recordVM.PatientId
                    };
                    medicalRecordRepo.Edit(updatedRecord, existingRecord.Item3.ID);
                }
                else
                {
                    var newRecord = new Medicsirecords
                    {
                        Diagnosis = recordVM.Diagnosis,
                        TreatmentPlan = recordVM.TreatmentPlan,
                        PatientId = recordVM.PatientId
                    };
                    medicalRecordRepo.Create(newRecord);
                }

                return (true, null, recordVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new MedicalRecordVM());
            }
        }
    }
}