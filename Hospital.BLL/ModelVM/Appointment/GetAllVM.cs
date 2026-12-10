namespace Hospital.BLL.ModelVM.Appointments
{
    public class GetAllAppointmentVM
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }

        public DateTime CreatedOn { get; set; } 
    }
}