using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.Medication
{
    public class MedicationVM
    {
        public int MedicationId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Range(typeof(decimal), "0", "1000000")]
        public decimal UnitPrice { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }
    }
}
