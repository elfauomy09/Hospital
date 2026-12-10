using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.Nurse
{
    public class NurseVM
    {
        [Required, MaxLength(100)]
        public string NurseId { get; set; }

        [Required, MaxLength(50)]
        public string Shift { get; set; }

        [Required, MaxLength(100)]
        public string Department { get; set; }

        [Required, MaxLength(50)]
        public string LicenseNumber { get; set; }

        public string? UserID { get; set; }
    }
}