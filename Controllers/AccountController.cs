using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountController(UserManager<User> userManager,
                                 SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // 👇 اول صفحة اختيار
        public IActionResult ChooseRole()
        {
            return View();
        }

        // ===============================
        // Parent Register
        // ===============================

        public IActionResult ParentRegister()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ParentRegister(User model, string password)
        {
            if (ModelState.IsValid)
            {
                model.Role = "Parent";
                model.UserName = model.Email;

                var result = await _userManager.CreateAsync(model, password);

                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(model, false);

                    return RedirectToAction("ParentLogin");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }

        // ===============================
        // Parent Login
        // ===============================

        public IActionResult ParentLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ParentLogin(string email, string password)
        {
            var result = await _signInManager.PasswordSignInAsync(
                email, password, false, false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Login Failed");

            return View();
        }


        // ===============================
        // Health Unit Login
        // ===============================

        public IActionResult HealthUnitLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> HealthUnitLogin(string email, string password)
        {
            var result = await _signInManager.PasswordSignInAsync(
                email, password, false, false);

            if (result.Succeeded)
            {
                // 👇 بعد اللوجين يروح صفحة التطعيمات
                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Login Failed");

            return View();
        }

        // ===============================
        // Create Health Unit (TEMP)
        // ===============================

        public IActionResult CreateHealthUnit()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHealthUnit(string email, string password)
        {
            var user = new User
            {
                UserName = email,
                Email = email,
                Role = "HealthUnit"
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                return Content("Health Unit Created Successfully");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View();
        }

    }
}
