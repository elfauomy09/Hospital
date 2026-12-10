namespace Hospital.BLL.Service.Abstraction
{
    public interface IPrescriptionService
    {
        public (bool, string?) Create(CreatePrescriptionVM createPrescriptionVM);
        public (bool, string?, EditPrescriptionVM?) Edit(EditPrescriptionVM editPrescriptionVM);
        public (bool, string?, PrescriptionVM?) Delete(string prescriptionId);
        public (bool, string?, List<GetAllPrescriptionVM>?) GetAll();
        public (bool, string?, PrescriptionVM?) Save(PrescriptionVM prescriptionVM);
    }
}