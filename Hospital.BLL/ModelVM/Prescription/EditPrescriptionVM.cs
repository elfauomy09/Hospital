using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.Prescription
{
    public class EditPrescriptionVM
    {
        [Required]
        public int PrescriptionId { get; set; }

        [Required]
        public DateTime IssuedDate { get; set; }

        [MaxLength(50)]
        public string? Status { get; set; }

        [MaxLength(500)]
        public string? Instructions { get; set; }

        public int? MedicalRecordId { get; set; }

        public string? PatientId { get; set; }
    }
}