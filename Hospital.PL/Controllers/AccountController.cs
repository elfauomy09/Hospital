using Hospital.BLL.ModelVM.AcountVM;
using Hospital.BLL.ModelVM.LoginVM;
using Hospital.DAL.DataBase;
using Hospital.DAL.Entities;
using Hospital.DAL.Enum;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> userManger;
        private readonly SignInManager<User> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly HospitalDbContext _context;

        public AccountController(
            UserManager<User> userManger,
            SignInManager<User> signInManager,
            RoleManager<IdentityRole> roleManager,
            HospitalDbContext context)
        {
            this.userManger = userManger;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email?.Trim();
            var userName = model.UserName?.Trim();
            var fullName = model.FullName?.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("Email", "Email is required.");
                return View(model);
            }

            var roleToAssign = model.Role == default ? Role.Patient : model.Role;

            var user = new User
            {
                UserName = userName,
                Email = email,
                FullName = fullName,
                Role = roleToAssign
            };

            var result = await userManger.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var selectedRole = roleToAssign.ToString();

                if (!await roleManager.RoleExistsAsync(selectedRole))
                {
                    await roleManager.CreateAsync(new IdentityRole(selectedRole));
                }

                if (!await userManger.IsInRoleAsync(user, selectedRole))
                {
                    await userManger.AddToRoleAsync(user, selectedRole);
                }

                if (roleToAssign == Role.Patient)
                {
                    var existingPatient = _context.Patients.FirstOrDefault(p => p.UserID == user.Id || p.Email == email);
                    if (existingPatient == null)
                    {
                        var patient = new Patient
                        {
                            ID = Guid.NewGuid().ToString(),
                            UserID = user.Id,
                            Email = email,
                            UserName = userName,
                            Allergies = "None",
                            BirthDate = new DateTime(2000, 1, 1),
                            Gender = default,
                            BloodType = default
                        };

                        _context.Patients.Add(patient);
                        await _context.SaveChangesAsync();
                    }
                }

                return RedirectToAction("Login");
            }

            foreach (var item in result.Errors)
            {
                ModelState.AddModelError("", item.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var loginInput = (model.Email ?? model.UserName)?.Trim();

            if (!string.IsNullOrWhiteSpace(loginInput))
            {
                var user = loginInput.Contains("@")
                    ? await userManger.FindByEmailAsync(loginInput)
                    : await userManger.FindByNameAsync(loginInput);

                if (user != null && !string.IsNullOrWhiteSpace(user.UserName))
                {
                    if (await userManger.CheckPasswordAsync(user, model.Password))
                    {
                        var isPersistent = Request.Form["remember"].Count > 0;

                        var roles = await userManger.GetRolesAsync(user);
                        bool isAdmin = roles.Contains("Admin") || user.Role == Role.Admin;

                        if (!isAdmin && !roles.Contains("Patient"))
                        {
                            if (!await roleManager.RoleExistsAsync("Patient"))
                            {
                                await roleManager.CreateAsync(new IdentityRole("Patient"));
                            }

                            await userManger.AddToRoleAsync(user, "Patient");
                        }

                        await signInManager.SignInAsync(user, isPersistent);

                        if (isAdmin)
                        {
                            return Redirect("/DashBoard/Index");
                        }

                        return Redirect("/PatientPortal/Index");
                    }
                }
            }

            ModelState.AddModelError("", "Invalid Email/UserName Or Password");
            return View(model);
        }

        public async Task<IActionResult> signout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}