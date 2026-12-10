using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.PrescriptionItem
{
    public class EditPrescriptionItemVM
    {
        [Required]
        public int PrescriptionItemId { get; set; }

        // Used by the PL to go back to the prescription's items page
        public int PrescriptionId { get; set; }

        [Required, MaxLength(100)]
        public string Frequency { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero")]
        public int Quantity { get; set; }

        [MaxLength(100)]
        public string? Duration { get; set; }
    }
}
