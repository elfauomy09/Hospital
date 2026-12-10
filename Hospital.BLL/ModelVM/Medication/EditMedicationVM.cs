using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.Medication
{
    public class EditMedicationVM
    {
        [Required]
        public int MedicationId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
        public int StockQuantity { get; set; }

        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Unit price must be between 0 and 1,000,000")]
        public decimal UnitPrice { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }
    }
}
