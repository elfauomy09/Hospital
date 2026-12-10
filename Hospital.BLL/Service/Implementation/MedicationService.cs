using Hospital.BLL.ModelVM.Medication;

namespace Hospital.BLL.Service.Implementation
{
    public class MedicationService : IMedicationService
    {
        private readonly IMedicationRepo medicationRepo;
        public MedicationService(IMedicationRepo medicationRepo)
        {
            this.medicationRepo = medicationRepo;
        }

        public (bool, string?) Create(CreateMedicationVM createMedicationVM)
        {
            try
            {
                if (createMedicationVM is null)
                    return (false, "Invalid medication data");

                if (string.IsNullOrWhiteSpace(createMedicationVM.Name))
                    return (false, "Name is required");

                if (createMedicationVM.StockQuantity < 0)
                    return (false, "Stock quantity cannot be negative");

                if (createMedicationVM.UnitPrice < 0)
                    return (false, "Unit price cannot be negative");

                if (createMedicationVM.ExpiryDate.HasValue && createMedicationVM.ExpiryDate.Value.Date <= DateTime.Today)
                    return (false, "Expiry date must be in the future");

                var name = createMedicationVM.Name.Trim().ToLower();
                var duplicate = medicationRepo.GetAll(m => m.Name.ToLower() == name);
                if (!duplicate.Item1 && duplicate.Item3 is { Count: > 0 })
                    return (false, "Medication already exists");

                var newMedication = new Medication
                {
                    Name = createMedicationVM.Name.Trim(),
                    StockQuantity = createMedicationVM.StockQuantity,
                    UnitPrice = createMedicationVM.UnitPrice,
                    ExpiryDate = createMedicationVM.ExpiryDate
                };

                var result = medicationRepo.Create(newMedication);
                if (result.Item1)
                    return (false, result.Item2);

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, MedicationVM?) Delete(int medicationId)
        {
            try
            {
                if (medicationId <= 0)
                    return (false, "Invalid medication ID", null);

                var existing = medicationRepo.GetById(medicationId);
                if (existing.Item1 || existing.Item3 is null)
                    return (false, existing.Item2 ?? "Medication not found", null);

                var deletedMedicationVM = new MedicationVM
                {
                    MedicationId = existing.Item3.MedicationId,
                    Name = existing.Item3.Name,
                    StockQuantity = existing.Item3.StockQuantity,
                    UnitPrice = existing.Item3.UnitPrice,
                    ExpiryDate = existing.Item3.ExpiryDate
                };

                var result = medicationRepo.Delete(medicationId);
                if (result.Item1)
                    return (false, result.Item2, null);

                return (true, null, deletedMedicationVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, EditMedicationVM?) Edit(EditMedicationVM editMedicationVM)
        {
            try
            {
                if (editMedicationVM is null)
                    return (false, "Invalid medication data", null);

                if (editMedicationVM.MedicationId <= 0)
                    return (false, "Invalid medication ID", null);

                if (string.IsNullOrWhiteSpace(editMedicationVM.Name))
                    return (false, "Name is required", null);

                if (editMedicationVM.StockQuantity < 0)
                    return (false, "Stock quantity cannot be negative", null);

                if (editMedicationVM.UnitPrice < 0)
                    return (false, "Unit price cannot be negative", null);

                if (editMedicationVM.ExpiryDate.HasValue && editMedicationVM.ExpiryDate.Value.Date <= DateTime.Today)
                    return (false, "Expiry date must be in the future", null);

                var oldMedication = medicationRepo.GetById(editMedicationVM.MedicationId);
                if (oldMedication.Item1 || oldMedication.Item3 is null)
                    return (false, oldMedication.Item2 ?? "Medication not found", null);

                var name = editMedicationVM.Name.Trim().ToLower();
                var duplicate = medicationRepo.GetAll(m => m.Name.ToLower() == name && m.MedicationId != editMedicationVM.MedicationId);
                if (!duplicate.Item1 && duplicate.Item3 is { Count: > 0 })
                    return (false, "Another medication with the same name already exists", null);

                var newMedication = new Medication
                {
                    Name = editMedicationVM.Name.Trim(),
                    StockQuantity = editMedicationVM.StockQuantity,
                    UnitPrice = editMedicationVM.UnitPrice,
                    ExpiryDate = editMedicationVM.ExpiryDate
                };

                var result = medicationRepo.Edit(newMedication, oldMedication.Item3.MedicationId);
                if (result.Item1)
                    return (false, result.Item2, null);

                return (true, null, editMedicationVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<GetAllMedicationVM>?) GetAll()
        {
            try
            {
                var result = medicationRepo.GetAll();

                if (result.Item1)
                    return (false, result.Item2 ?? "No medications found", new List<GetAllMedicationVM>());

                var getAllMedicationVM = result.Item3?
                    .Select(m => new GetAllMedicationVM
                    {
                        MedicationId = m.MedicationId,
                        Name = m.Name,
                        StockQuantity = m.StockQuantity,
                        UnitPrice = m.UnitPrice,
                        ExpiryDate = m.ExpiryDate
                    })
                    .ToList() ?? new List<GetAllMedicationVM>();

                return (true, null, getAllMedicationVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllMedicationVM>());
            }
        }

        public (bool, string?, MedicationVM?) Save(MedicationVM medicationVM)
        {
            try
            {
                if (medicationVM is null)
                    return (false, "Invalid medication data", null);

                if (string.IsNullOrWhiteSpace(medicationVM.Name))
                    return (false, "Name is required", null);

                if (medicationVM.StockQuantity < 0)
                    return (false, "Stock quantity cannot be negative", null);

                if (medicationVM.UnitPrice < 0)
                    return (false, "Unit price cannot be negative", null);

                if (medicationVM.ExpiryDate.HasValue && medicationVM.ExpiryDate.Value.Date <= DateTime.Today)
                    return (false, "Expiry date must be in the future", null);

                var existing = medicationVM.MedicationId > 0
                    ? medicationRepo.GetById(medicationVM.MedicationId)
                    : (true, (string?)null, (Medication?)null);

                var medication = new Medication
                {
                    Name = medicationVM.Name.Trim(),
                    StockQuantity = medicationVM.StockQuantity,
                    UnitPrice = medicationVM.UnitPrice,
                    ExpiryDate = medicationVM.ExpiryDate
                };

                if (!existing.Item1 && existing.Item3 is not null)
                {
                    var editResult = medicationRepo.Edit(medication, existing.Item3.MedicationId);
                    if (editResult.Item1)
                        return (false, editResult.Item2, null);
                }
                else
                {
                    var createResult = medicationRepo.Create(medication);
                    if (createResult.Item1)
                        return (false, createResult.Item2, null);

                    medicationVM.MedicationId = medication.MedicationId;
                }

                return (true, null, medicationVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
    }
}
