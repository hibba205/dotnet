using authapp.Models;
using authapp.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace authapp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> SignInManager)
        {
            this.userManager = userManager;
            this.signInManager = SignInManager;
            
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { FirstName = model.FirstName, LastName = model.LastName, Email = model.Email, PasswordHash = model.Password, Course = model.Course, Gender = model.Gender };
                var result = await userManager.CreateAsync(user);
                return RedirectToAction("Login", "Account");
            }
            return View(model);
            // return Content("Register");
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            return View();
            // return Content("Login");
        }
        public IActionResult Dashboard()
        {
            return View();
        }
          public IActionResult Logout()
        {
            return View();
        }
    }
}