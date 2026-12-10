namespace Hospital.BLL.ModelVM.Patients
{
    public class PatientVM
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string ID { get; set; }
        public Gender Gender { get; set; }
        public BloodType BloodType { get; set; }
        public DateTime BirthDate { get; set; }
        public string Allergies { get; set; }
    }
}
