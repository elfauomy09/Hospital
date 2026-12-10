namespace Hospital.BLL.ModelVM.PrescriptionItem
{
    public class GetAllPrescriptionItemVM
    {
        public int PrescriptionItemId { get; set; }
        public int PrescriptionId { get; set; }
        public int MedicationId { get; set; }
        public string? MedicationName { get; set; }
        public string Frequency { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string? Duration { get; set; }
    }
}
