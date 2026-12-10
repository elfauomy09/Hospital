namespace Hospital.BLL.Service.Abstraction
{
    public interface IUserService
    {
        public (bool, string?) Create(CreateUserVM createUserVM);
        public (bool, string?, EditUserVM?) Edit(EditUserVM editUserVM);
        public (bool, string?, UserVM? ) Delete(string UserID);
        public (bool, string?, List<GetAllUserVM>?) GetAll();
        public (bool, string?, UserVM?) Save(UserVM userVM);

    }
}
