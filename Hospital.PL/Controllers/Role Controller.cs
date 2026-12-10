using Hospital.BLL.ModelVM.AcountVM.Role;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    public class Role_Controller : Controller
    {
        public Role_Controller(RoleManager<IdentityRole> roleManager)
        {
            RoleManager = roleManager;
        }

        public RoleManager<IdentityRole> RoleManager { get; }

        [HttpGet]
        public IActionResult Creat()
        {
            return View();
        }

        [HttpPost]
            public async Task<IActionResult> Create(RoleVM roleVM)
        {        

            

                var getRoleByName = await RoleManager.FindByNameAsync(roleVM.Name);


            if (getRoleByName is not { })
            {

                var role = new IdentityRole() { Name = roleVM.Name };
                var result = await RoleManager.CreateAsync(role);
                return RedirectToAction("Index");

            }
 
             return View(roleVM);
        }
           
        }

    }

