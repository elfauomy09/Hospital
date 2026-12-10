namespace Hospital.BLL.ModelVM.Users
{
    public class CreateUserVM
    {
        [Required]
        [MinLength(2,ErrorMessage = "Name must be at least 2 characters")]
        public string FullName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
        [Required]
        [MinLength(10,ErrorMessage = "Password must be at least 10 characters")]
        public string Password { get; set; }
        [Required]
        public Role Role { get; set; }
        
    }
}
