using Hospital.BLL.ModelVM.Medication;

namespace Hospital.BLL.Service.Abstraction
{
    public interface IMedicationService
    {
        public (bool, string?) Create(CreateMedicationVM createMedicationVM);
        public (bool, string?, EditMedicationVM?) Edit(EditMedicationVM editMedicationVM);
        public (bool, string?, MedicationVM?) Delete(int medicationId);
        public (bool, string?, List<GetAllMedicationVM>?) GetAll();
        public (bool, string?, MedicationVM?) Save(MedicationVM medicationVM);
    }
}
