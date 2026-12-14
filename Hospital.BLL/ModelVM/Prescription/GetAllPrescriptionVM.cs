namespace Hospital.BLL.ModelVM.Prescription
{
    public class GetAllPrescriptionVM
    {
        public int PrescriptionId { get; set; }
        public DateTime IssuedDate { get; set; }
        public string? Status { get; set; }
        public string? Instructions { get; set; }
        public string? PatientId { get; set; }
        public int? MedicalRecordId { get; set; }
    }
}