
namespace Hospital.BLL.ModelVM.Doctor
{
    public class CreatDoctorVM
    {
        public string Specialization { get; set; }
        [Required, MaxLength(50)]
        public string LicenseNumber { get; set; }
        public decimal Price { get; set; }
    }
}
