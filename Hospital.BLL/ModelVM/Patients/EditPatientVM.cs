namespace Hospital.BLL.ModelVM.Patients
{
    public class EditPatientVM
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string ID { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public Gender Gender { get; set; }

        [Required]
        public BloodType BloodType { get; set; }

        [Required]
        public DateTime BirthDate { get; set; }

        [Required]
        public string Allergies { get; set; } = "None";
    }
}
