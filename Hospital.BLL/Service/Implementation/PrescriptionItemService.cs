using Hospital.BLL.ModelVM.PrescriptionItem;

namespace Hospital.BLL.Service.Implementation
{
    public class PrescriptionItemService : IPrescriptionItemService
    {
        private readonly IPrescriptionItemRepo prescriptionItemRepo;
        private readonly IPrescriptionRepo prescriptionRepo;
        private readonly IMedicationRepo medicationRepo;

        public PrescriptionItemService(
            IPrescriptionItemRepo prescriptionItemRepo,
            IPrescriptionRepo prescriptionRepo,
            IMedicationRepo medicationRepo)
        {
            this.prescriptionItemRepo = prescriptionItemRepo;
            this.prescriptionRepo = prescriptionRepo;
            this.medicationRepo = medicationRepo;
        }

        public (bool, string?) Create(CreatePrescriptionItemVM createPrescriptionItemVM)
        {
            try
            {
                if (createPrescriptionItemVM is null)
                    return (false, "Invalid prescription item data");

                if (createPrescriptionItemVM.PrescriptionId <= 0)
                    return (false, "Invalid prescription ID");

                if (createPrescriptionItemVM.MedicationId <= 0)
                    return (false, "Invalid medication ID");

                if (string.IsNullOrWhiteSpace(createPrescriptionItemVM.Frequency))
                    return (false, "Frequency is required");

                if (createPrescriptionItemVM.Quantity <= 0)
                    return (false, "Quantity must be greater than zero");

                var prescription = prescriptionRepo.GetById(createPrescriptionItemVM.PrescriptionId);
                if (prescription.Item1 || prescription.Item3 is null)
                    return (false, "Prescription not found");

                var medication = medicationRepo.GetById(createPrescriptionItemVM.MedicationId);
                if (medication.Item1 || medication.Item3 is null)
                    return (false, "Medication not found");

                var duplicate = prescriptionItemRepo.GetAll(i =>
                    i.PrescriptionId == createPrescriptionItemVM.PrescriptionId &&
                    i.MedicationId == createPrescriptionItemVM.MedicationId);
                if (!duplicate.Item1 && duplicate.Item3 is { Count: > 0 })
                    return (false, "This medication is already in the prescription");

                var newItem = new PrescriptionItem
                {
                    PrescriptionId = createPrescriptionItemVM.PrescriptionId,
                    MedicationId = createPrescriptionItemVM.MedicationId,
                    Frequency = createPrescriptionItemVM.Frequency.Trim(),
                    Quantity = createPrescriptionItemVM.Quantity,
                    Duration = createPrescriptionItemVM.Duration
                };

                var result = prescriptionItemRepo.Create(newItem);
                if (result.Item1)
                    return (false, result.Item2);

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, PrescriptionItemVM?) Delete(int prescriptionItemId)
        {
            try
            {
                if (prescriptionItemId <= 0)
                    return (false, "Invalid prescription item ID", null);

                var existing = prescriptionItemRepo.GetById(prescriptionItemId);
                if (existing.Item1 || existing.Item3 is null)
                    return (false, existing.Item2 ?? "Prescription item not found", null);

                var deletedItemVM = new PrescriptionItemVM
                {
                    PrescriptionItemId = existing.Item3.PrescriptionItemId,
                    PrescriptionId = existing.Item3.PrescriptionId ?? 0,
                    MedicationId = existing.Item3.MedicationId ?? 0,
                    Frequency = existing.Item3.Frequency,
                    Quantity = existing.Item3.Quantity,
                    Duration = existing.Item3.Duration
                };

                var result = prescriptionItemRepo.Delete(prescriptionItemId);
                if (result.Item1)
                    return (false, result.Item2, null);

                return (true, null, deletedItemVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, EditPrescriptionItemVM?) Edit(EditPrescriptionItemVM editPrescriptionItemVM)
        {
            try
            {
                if (editPrescriptionItemVM is null)
                    return (false, "Invalid prescription item data", null);

                if (editPrescriptionItemVM.PrescriptionItemId <= 0)
                    return (false, "Invalid prescription item ID", null);

                if (string.IsNullOrWhiteSpace(editPrescriptionItemVM.Frequency))
                    return (false, "Frequency is required", null);

                if (editPrescriptionItemVM.Quantity <= 0)
                    return (false, "Quantity must be greater than zero", null);

                var oldItem = prescriptionItemRepo.GetById(editPrescriptionItemVM.PrescriptionItemId);
                if (oldItem.Item1 || oldItem.Item3 is null)
                    return (false, oldItem.Item2 ?? "Prescription item not found", null);

                var newItem = new PrescriptionItem
                {
                    Frequency = editPrescriptionItemVM.Frequency.Trim(),
                    Quantity = editPrescriptionItemVM.Quantity,
                    Duration = editPrescriptionItemVM.Duration
                };

                var result = prescriptionItemRepo.Edit(newItem, oldItem.Item3.PrescriptionItemId);
                if (result.Item1)
                    return (false, result.Item2, null);

                return (true, null, editPrescriptionItemVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<GetAllPrescriptionItemVM>?) GetAll()
        {
            try
            {
                var result = prescriptionItemRepo.GetAll(i => true);

                if (result.Item1)
                    return (false, result.Item2 ?? "No prescription items found", new List<GetAllPrescriptionItemVM>());

                var medicationNames = new Dictionary<int, string>();
                var medications = medicationRepo.GetAll();
                if (!medications.Item1 && medications.Item3 is not null)
                    medicationNames = medications.Item3.ToDictionary(m => m.MedicationId, m => m.Name);

                var getAllItemsVM = result.Item3?
                    .Select(i => new GetAllPrescriptionItemVM
                    {
                        PrescriptionItemId = i.PrescriptionItemId,
                        PrescriptionId = i.PrescriptionId ?? 0,
                        MedicationId = i.MedicationId ?? 0,
                        MedicationName = i.MedicationId.HasValue
                            ? medicationNames.GetValueOrDefault(i.MedicationId.Value)
                            : null,
                        Frequency = i.Frequency,
                        Quantity = i.Quantity,
                        Duration = i.Duration
                    })
                    .ToList() ?? new List<GetAllPrescriptionItemVM>();

                return (true, null, getAllItemsVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllPrescriptionItemVM>());
            }
        }
        public (bool, string?, PrescriptionItemVM?) Save(PrescriptionItemVM prescriptionItemVM)
        {
            try
            {
                if (prescriptionItemVM is null)
                    return (false, "Invalid prescription item data", null);

                if (string.IsNullOrWhiteSpace(prescriptionItemVM.Frequency))
                    return (false, "Frequency is required", null);

                if (prescriptionItemVM.Quantity <= 0)
                    return (false, "Quantity must be greater than zero", null);

                var existing = prescriptionItemVM.PrescriptionItemId > 0
                    ? prescriptionItemRepo.GetById(prescriptionItemVM.PrescriptionItemId)
                    : (true, (string?)null, (PrescriptionItem?)null);

                if (!existing.Item1 && existing.Item3 is not null)
                {
                    var updatedItem = new PrescriptionItem
                    {
                        Frequency = prescriptionItemVM.Frequency.Trim(),
                        Quantity = prescriptionItemVM.Quantity,
                        Duration = prescriptionItemVM.Duration
                    };

                    var editResult = prescriptionItemRepo.Edit(updatedItem, existing.Item3.PrescriptionItemId);
                    if (editResult.Item1)
                        return (false, editResult.Item2, null);
                }
                else
                {
                    if (prescriptionItemVM.PrescriptionId <= 0)
                        return (false, "Invalid prescription ID", null);

                    if (prescriptionItemVM.MedicationId <= 0)
                        return (false, "Invalid medication ID", null);

                    var prescription = prescriptionRepo.GetById(prescriptionItemVM.PrescriptionId);
                    if (prescription.Item1 || prescription.Item3 is null)
                        return (false, "Prescription not found", null);

                    var medication = medicationRepo.GetById(prescriptionItemVM.MedicationId);
                    if (medication.Item1 || medication.Item3 is null)
                        return (false, "Medication not found", null);

                    var newItem = new PrescriptionItem
                    {
                        PrescriptionId = prescriptionItemVM.PrescriptionId,
                        MedicationId = prescriptionItemVM.MedicationId,
                        Frequency = prescriptionItemVM.Frequency.Trim(),
                        Quantity = prescriptionItemVM.Quantity,
                        Duration = prescriptionItemVM.Duration
                    };

                    var createResult = prescriptionItemRepo.Create(newItem);
                    if (createResult.Item1)
                        return (false, createResult.Item2, null);

                    prescriptionItemVM.PrescriptionItemId = newItem.PrescriptionItemId;
                }

                return (true, null, prescriptionItemVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
    }
}
