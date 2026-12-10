namespace Hospital.BLL.ModelVM.Users
{
    public class GetAllUserVM
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public Role Role { get; set; }
        public IsActive IsActive { get; set; }
    }
}
