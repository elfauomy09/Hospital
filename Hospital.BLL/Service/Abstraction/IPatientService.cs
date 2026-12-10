namespace Hospital.BLL.Service.Abstraction
{
    public interface IPatientService
    {
        public (bool, string?) Create(CreatePatientVM createpatientVM);
        public (bool, string?, EditPatientVM?) Edit(EditPatientVM editpatientVM);
        public (bool, string?, PatientVM?) Delete(string PatientID);
        public (bool, string?, List<GetAllPatientVM>?) GetAll();
        public (bool, string?, PatientVM?) Save(PatientVM patientVM);
    }
}
