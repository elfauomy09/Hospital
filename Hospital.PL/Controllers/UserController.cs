using Hospital.BLL.ModelVM.Users;
namespace Hospital.PL.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService userService  ;
        public UserController(IUserService userService)
        {
            this.userService = userService;
        }
        public IActionResult Create()
        {
            return View(new CreateUserVM());
        }

        public IActionResult SaveCreate(CreateUserVM UserVM)
        {
            var result = userService.Create(UserVM);
            if (result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Create", UserVM);
            }

            return RedirectToAction("GetAll");
        }

        public IActionResult GetAll()
        {
            var result = userService.GetAll();
            return View(result.Item3);
        }

        public IActionResult Edit()
        {
            return View(new EditUserVM());
        }
        public IActionResult SaveEdit(EditUserVM UserVM)
        {
            var result = userService.Edit(UserVM);
            if (!result.Item1)
            {
                ViewBag.MessageError = result.Item2;
                return View("Edit", UserVM);
            }

            return RedirectToAction("GetAll");
        }

        public IActionResult Delete(string userID)
        {
            var result = userService.Delete(userID);
            return RedirectToAction("GetAll");
        }
    }
}
