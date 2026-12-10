namespace Hospital.BLL.ModelVM.Appointments
{
    public class AppointmentVM
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }
        public string? Notes { get; set; }
        public string? PatientId { get; set; }
        public string? DoctorId { get; set; }
        public string? NurseId { get; set; }
    }
}