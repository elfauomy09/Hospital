namespace Hospital.BLL.Service.Implementation
{
    public class UserService : IUserService
    {
        private IUserRepo userRepo;
        public UserService(IUserRepo userRepo)
        {
                this.userRepo = userRepo;
        }
        public (bool, string?) Create(CreateUserVM createUserVM)
        {
            try
            {
                //Check is not null
                if (createUserVM is null)
                    return (false, "Invalid user data");

                //Check Enum is Valid
                if (!Enum.IsDefined(typeof(Role), createUserVM.Role))
                    return (false, "Invalid user role");

                //Check not Empty Data
                if (string.IsNullOrWhiteSpace(createUserVM.FullName) ||
                    string.IsNullOrWhiteSpace(createUserVM.Email)    ||
                    string.IsNullOrWhiteSpace(createUserVM.Password)     )
                    return (false, "Full name, email, and password are required");
                
                //Check Unique Email
                var checkEmail = userRepo.GetByFilter(u => u.Email.ToLower() == createUserVM.Email.ToLower());
                if (checkEmail.Item1)
                    return (false, "Email already exists");
                
                //Add New User
                var newUser = new User
                {
                    FullName = createUserVM.FullName,
                    Email = createUserVM.Email,
                    Password = createUserVM.Password,
                    Role = createUserVM.Role
                };

                var result = userRepo.Create(newUser);
                return (result);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }




        public (bool, string?, UserVM? ) Delete(string UserID)
        {
            try
            {
                //Check is not null
                if (string.IsNullOrWhiteSpace(UserID))
                    return (false, "Invalid user ID", null);

                var result = userRepo.GetByFilter(u => u.ID == UserID);

                var deletedUserVm = new UserVM
                {
                    FullName = result.Item3.FullName,
                    Email = result.Item3.Email,
                    Role = result.Item3.Role
                };
               
                userRepo.Delete(UserID);

                return (true, null, deletedUserVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }



        public (bool, string?, EditUserVM) Edit(EditUserVM editUserVM)
        {
            try
            {
                // Check is not null
                if (editUserVM is null)
                    return (false, "Invalid user data",null);

                // Check Enum is Valid
                if (!Enum.IsDefined(typeof(Role), editUserVM.Role))
                    return (false, "Invalid user role",null);

                // Check not Empty Data
                if (string.IsNullOrWhiteSpace(editUserVM.FullName) ||
                    string.IsNullOrWhiteSpace(editUserVM.Email) ||
                    string.IsNullOrWhiteSpace(editUserVM.Password))
                    return (false, "Full name, email, and password are required",null);

                // Get oldUser
                var oldUser = userRepo.GetByFilter(u => u.Email.ToLower() == editUserVM.Email.ToLower());
              
                // Map Updated User
                var newUser = new User
                {
                    FullName = editUserVM.FullName,
                    Email = editUserVM.Email,
                    Password = editUserVM.Password,
                    Role = editUserVM.Role
                };

                // Call Repo Edit directly
                 var result =userRepo.Edit(newUser, oldUser.Item3.ID);

                return (true, null, editUserVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message,null);
            }
        }



        

        public (bool, string?, List<GetAllUserVM>) GetAll()
        {
            try
            {
                var result = userRepo.GetAll(u => true);

                if (!result.Item1)
                    return (false, result.Item2 ?? "No users found", new List<GetAllUserVM>());

                var getalluserVm = result.Item3?.Select(u => new GetAllUserVM
                    { Id = u.ID,FullName = u.FullName, Email = u.Email,Role = u.Role,IsActive = u.IsActive}).ToList() ?? new List<GetAllUserVM>();

                return (true, null, getalluserVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllUserVM>());
            }
        }



        public (bool, string?, UserVM) Save(UserVM userVM)
        {
            try
            {
                if (userVM is null)
                    return (false, "Invalid user data", new UserVM());

                if (!Enum.IsDefined(typeof(Role), userVM.Role))
                    return (false, "Invalid user role", new UserVM());

                if (string.IsNullOrWhiteSpace(userVM.FullName) || string.IsNullOrWhiteSpace(userVM.Email))
                    return (false, "Full name and email are required", new UserVM());

                var User = userRepo.GetByFilter(u => u.Email.ToLower() == userVM.Email.Trim().ToLower());

                if (User.Item3 is not null)
                {
                    var updatedUser = new User
                    {
                        FullName = userVM.FullName,
                        Email = userVM.Email,
                        Role = userVM.Role
                    };
                    userRepo.Edit(updatedUser, User.Item3.ID);
                }
                else
                {
                    var newUser = new User
                    {
                        FullName = userVM.FullName,
                        Email = userVM.Email,
                        Role = userVM.Role
                    };
                    userRepo.Create(newUser);
                }

                return (true, null, userVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new UserVM());
            }
        }


    }
}
