namespace Hospital.BLL.ModelVM.MedicalRecords
{
    public class MedicalRecordVM
    {
        public int MedicalRecordId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? TreatmentPlan { get; set; }
        public string? Diagnosis { get; set; }
        public string? Symptoms { get; set; }

        public int? AppointmentId { get; set; }
        public string? NurseId { get; set; }
        public string? DoctorId { get; set; }
    }
}