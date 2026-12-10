using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.PrescriptionItem
{
    public class PrescriptionItemVM
    {
        public int PrescriptionItemId { get; set; }

        public int PrescriptionId { get; set; }

        public int MedicationId { get; set; }

        [Required, MaxLength(100)]
        public string Frequency { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [MaxLength(100)]
        public string? Duration { get; set; }
    }
}
