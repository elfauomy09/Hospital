using Hospital.BLL.ModelVM.PrescriptionItem;

namespace Hospital.BLL.Service.Abstraction
{
    public interface IPrescriptionItemService
    {
        public (bool, string?) Create(CreatePrescriptionItemVM createPrescriptionItemVM);
        public (bool, string?, EditPrescriptionItemVM?) Edit(EditPrescriptionItemVM editPrescriptionItemVM);
        public (bool, string?, PrescriptionItemVM?) Delete(int prescriptionItemId);
        public (bool, string?, List<GetAllPrescriptionItemVM>?) GetAll();
        public (bool, string?, PrescriptionItemVM?) Save(PrescriptionItemVM prescriptionItemVM);
    }
}
