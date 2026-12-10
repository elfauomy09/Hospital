using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.Nurse
{
    public class CreateNurseVM
    {
        [Required, MaxLength(50)]
        public string Shift { get; set; }

        [Required, MaxLength(100)]
        public string Department { get; set; }

        [Required, MaxLength(50)]
        public string LicenseNumber { get; set; }

        [Required]
        public string UserID { get; set; }
    }
}


