
namespace Hospital.BLL.ModelVM.Appointments
{
    public class EditAppointmentVM
    {
        [Required]
        public int AppointmentId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public string Status { get; set; }

        public string? Notes { get; set; }

        [Required]
        public string? PatientId { get; set; }

        [Required]
        public string? DoctorId { get; set; }

        public string? NurseId { get; set; }
    }
}