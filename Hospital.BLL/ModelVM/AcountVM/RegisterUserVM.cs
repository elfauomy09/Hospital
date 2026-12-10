using System.ComponentModel.DataAnnotations;
using Hospital.DAL.Enum;
namespace Hospital.BLL.ModelVM.AcountVM
{
    public class RegisterUserVM
    {
        [Required, MinLength(6)]
        public string FullName { get; set; }
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public Hospital.DAL.Enum.Role Role { get; set; }
    }
}