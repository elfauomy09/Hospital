namespace Hospital.BLL.Service.Abstraction
{
    public interface IMedicalRecordService
    {
        public (bool, string?) Create(CreateMedicalRecordVM createMedicalRecordVM);
        public (bool, string?, EditMedicalRecordVM?) Edit(EditMedicalRecordVM editMedicalRecordVM);
        public (bool, string?, MedicalRecordVM?) Delete(string RecordID);
        public (bool, string?, List<GetAllMedicalRecordVM>?) GetAll();
        public (bool, string?, MedicalRecordVM?) Save(MedicalRecordVM medicalRecordVM);
    }
}