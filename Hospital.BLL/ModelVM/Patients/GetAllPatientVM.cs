namespace Hospital.BLL.ModelVM.Patients
{
    public class GetAllPatientVM
    {
        public string Id { get; set; }
        public  string UserName { get; set; }
        public string Email { get; set; }
        public Gender Gender { get; set; }
        public BloodType BloodType { get; set; }
        public DateTime BirthDate { get; set; }
        public string Allergies { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
