using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.PrescriptionItem
{
    public class CreatePrescriptionItemVM
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid prescription")]
        public int PrescriptionId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a medication")]
        [Display(Name = "Medication")]
        public int MedicationId { get; set; }

        [Required, MaxLength(100)]
        public string Frequency { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero")]
        public int Quantity { get; set; }

        [MaxLength(100)]
        public string? Duration { get; set; }
    }
}
