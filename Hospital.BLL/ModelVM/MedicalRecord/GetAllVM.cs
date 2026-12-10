namespace Hospital.BLL.ModelVM.MedicalRecords
{
    public class GetAllMedicalRecordVM
    {
        public int MedicalRecordId { get; set; }
        public int? AppointmentId { get; set; }
        public string? Diagnosis { get; set; }
        public string? DoctorId { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime CreatedOn { get; set; } 
    }
}