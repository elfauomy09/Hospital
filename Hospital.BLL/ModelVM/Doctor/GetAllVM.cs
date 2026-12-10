

namespace Hospital.BLL.ModelVM.Doctor
{
    public class GetAllVM
    {
        public string DoctorId { get; set; }
        [Required, MaxLength(100)]
        public string Specialization { get; set; }
        [Required, MaxLength(50)]
        public string LicenseNumber { get; set; }
        public decimal Price { get; set; }
    }
}
