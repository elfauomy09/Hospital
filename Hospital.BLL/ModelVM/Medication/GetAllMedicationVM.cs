namespace Hospital.BLL.ModelVM.Medication
{
    public class GetAllMedicationVM
    {
        public int MedicationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
