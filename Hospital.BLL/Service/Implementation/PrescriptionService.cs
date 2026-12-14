
using Hospital.BLL.ModelVM.MedicalRecords;
using Hospital.DAL.Repo.Abstraction;

namespace Hospital.BLL.Service.Implementation
{
    public class PrescriptionService : IPrescriptionService
    {
        private IPrescriptionRepo prescriptionRepo;

        public PrescriptionService(IPrescriptionRepo prescriptionRepo)
        {
            this.prescriptionRepo = prescriptionRepo;
        }

        (bool, string?) IPrescriptionService.Create(CreatePrescriptionVM createPrescriptionVM)
        {
            try
            {
                if (createPrescriptionVM is null)
                    return (false, "Invalid prescription data");

                if (string.IsNullOrWhiteSpace(createPrescriptionVM.Status))
                    return (false, "Status is required");

                if (string.IsNullOrWhiteSpace(createPrescriptionVM.Instructions))
                    return (false, "Instructions are required");

                if (string.IsNullOrWhiteSpace(createPrescriptionVM.PatientId))
                    return (false, "Patient ID is required");

                var newPrescription = new Prescription
                {
                    IssuedDate = createPrescriptionVM.IssuedDate,
                    Status = createPrescriptionVM.Status,
                    Instructions = createPrescriptionVM.Instructions,
                    MedicalRecordId = createPrescriptionVM.MedicalRecordId,
                    PatientId = createPrescriptionVM.PatientId
                };

                prescriptionRepo.Create(newPrescription);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        (bool, string?, PrescriptionVM?) IPrescriptionService.Delete(string prescriptionId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(prescriptionId))
                    return (false, "Invalid prescription ID", null);

                var result = prescriptionRepo.GetAll(p => p.PrescriptionId == prescriptionId);
                var prescriptionEntity = result.Item3?.FirstOrDefault();

                var deletedPrescriptionVM = new PrescriptionVM
                {
                    PrescriptionId = prescriptionEntity?.PrescriptionId ?? string.Empty,
                    IssuedDate = prescriptionEntity?.IssuedDate ?? default,
                    Status = prescriptionEntity?.Status,
                    Instructions = prescriptionEntity?.Instructions,
                    MedicalRecordId = prescriptionEntity?.MedicalRecordId,
                    PatientId = prescriptionEntity?.PatientId
                };

                prescriptionRepo.Delete(prescriptionId);
                return (true, null, deletedPrescriptionVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        (bool, string?, EditPrescriptionVM?) IPrescriptionService.Edit(EditPrescriptionVM editPrescriptionVM)
        {
            try
            {
                if (editPrescriptionVM is null)
                    return (false, "Invalid prescription data", null);

                if (string.IsNullOrWhiteSpace(editPrescriptionVM.PrescriptionId))
                    return (false, "Invalid prescription ID", null);

                if (string.IsNullOrWhiteSpace(editPrescriptionVM.Status))
                    return (false, "Status is required", null);

                if (string.IsNullOrWhiteSpace(editPrescriptionVM.Instructions))
                    return (false, "Instructions are required", null);

                var oldPrescriptionResult = prescriptionRepo.GetAll(p => p.PrescriptionId == editPrescriptionVM.PrescriptionId);
                var oldPrescription = oldPrescriptionResult.Item3?.FirstOrDefault();

                var newEditPrescription = new Prescription
                {
                    PrescriptionId = editPrescriptionVM.PrescriptionId,
                    IssuedDate = editPrescriptionVM.IssuedDate,
                    Status = editPrescriptionVM.Status,
                    Instructions = editPrescriptionVM.Instructions,
                    MedicalRecordId = editPrescriptionVM.MedicalRecordId,
                    PatientId = editPrescriptionVM.PatientId
                };

                prescriptionRepo.Edit(newEditPrescription, oldPrescription?.PrescriptionId ?? editPrescriptionVM.PrescriptionId);
                return (true, null, editPrescriptionVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        (bool, string?, List<GetAllPrescriptionVM>?) IPrescriptionService.GetAll()
        {
            try
            {
                var result = prescriptionRepo.GetAll(p => true);
                if (result.Item1)
                    return (false, result.Item2 ?? "No prescriptions found", new List<GetAllPrescriptionVM>());

                var getAllPrescriptionVm = result.Item3
                    .Select(p => new GetAllPrescriptionVM
                    {
                        PrescriptionId = p.PrescriptionId,
                        IssuedDate = p.IssuedDate,
                        Status = p.Status,
                        Instructions = p.Instructions,
                        MedicalRecordId = p.MedicalRecordId,
                        MedicalRecordId = p.MedicalRecordId,
                        PatientId = p.PatientId
                    })
                    .ToList();

                return (true, null, getAllPrescriptionVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllPrescriptionVM>());
            }
        }

        (bool, string?, PrescriptionVM?) IPrescriptionService.Save(PrescriptionVM prescriptionVM)
        {
            try
            {
                if (prescriptionVM is null)
                    return (false, "Invalid prescription data", new PrescriptionVM());

                if (string.IsNullOrWhiteSpace(prescriptionVM.Status))
                    return (false, "Status is required", new PrescriptionVM());

                if (string.IsNullOrWhiteSpace(prescriptionVM.Instructions))
                    return (false, "Instructions are required", new PrescriptionVM());

                var existingPrescriptionResult = prescriptionRepo.GetAll(p => p.PrescriptionId == prescriptionVM.PrescriptionId);
                var existingPrescription = existingPrescriptionResult.Item3?.FirstOrDefault();

                if (existingPrescription is not null)
                {
                    var updatedPrescription = new Prescription
                    {
                        PrescriptionId = existingPrescription.PrescriptionId,
                        IssuedDate = prescriptionVM.IssuedDate,
                        Status = prescriptionVM.Status,
                        Instructions = prescriptionVM.Instructions,
                        MedicalRecordId = prescriptionVM.MedicalRecordId,
                        PatientId = prescriptionVM.PatientId
                    };

                    prescriptionRepo.Edit(updatedPrescription, existingPrescription.PrescriptionId);
                }
                else
                {
                    var newPrescription = new Prescription
                    {
                        IssuedDate = prescriptionVM.IssuedDate,
                        Status = prescriptionVM.Status,
                        Instructions = prescriptionVM.Instructions,
                        MedicalRecordId = prescriptionVM.MedicalRecordId,
                        PatientId = prescriptionVM.PatientId
                    };

                    prescriptionRepo.Create(newPrescription);
                }

                return (true, null, prescriptionVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new PrescriptionVM());
            }
        }
    }
}