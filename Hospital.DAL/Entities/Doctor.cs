
namespace Hospital.DAL.Entities


{
    public class Doctor : AdminConfig
    {
        public Doctor(string licenseNumber, string specialization, decimal price)
        {
            LicenseNumber = licenseNumber;
            Specialization = specialization;
            Price = price;
        }

        public string DoctorId { get; set; }
        public string Specialization { get; set; }
        public string LicenseNumber { get; set; }
        public decimal Price { get; set; }

        //Navigation Property
        [ForeignKey("User")]
        public string? UserID { get; set; }
        public User? User { get; set; }

        public List<DoctorSchedule> DoctorSchedules { get; set; }

        public List<Appointment> Appointments { get; set; }

        public List<MedicalRecord> MedicalRecords { get; set; }
    }
}
