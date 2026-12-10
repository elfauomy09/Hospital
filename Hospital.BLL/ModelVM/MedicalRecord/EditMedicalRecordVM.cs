using System.ComponentModel.DataAnnotations;

namespace Hospital.BLL.ModelVM.MedicalRecords
{
    public class EditMedicalRecordVM
    {
        [Required]
        public int MedicalRecordId { get; set; }

        [Required]
        public int? AppointmentId { get; set; }

        [Required]
        public string? DoctorId { get; set; }

        public string? NurseId { get; set; }

        [Required]
        public string? Symptoms { get; set; }

        [Required]
        public string? Diagnosis { get; set; }

        public string? TreatmentPlan { get; set; }
    }
}