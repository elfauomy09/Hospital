
namespace Hospital.BLL.ModelVM.Appointments
{
    public class CreateAppointmentVM
    {
        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public DateTime StartTime { get; set; } = DateTime.Now;

        [Required]
        public DateTime EndTime { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Pending";

        public string? Notes { get; set; }

        [Required]
        public string? PatientId { get; set; }

        [Required]
        public string? DoctorId { get; set; }

        public string? NurseId { get; set; }
    }
}