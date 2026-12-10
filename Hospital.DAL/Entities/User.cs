using Hospital.DAL.Enum;
using Microsoft.AspNetCore.Identity;
namespace Hospital.DAL.Entities
{
    public class User :IdentityUser
    {
        [NotMapped]
        public string ID
        {
            get => Id;
            set => Id = value;
        }
        public  string FullName { get; set; }
        [NotMapped]
        public  string Password { get; set; }
        public Role Role { get; set; }
        public IsActive IsActive { get; set; }
        


        //Navigation Property
        public List<Patient> Patients { get; set; }
        public List<Doctor> Doctors { get; set; }
        public List<Nurse> Nurse { get; set; }

    }
}
