using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly SignInManager<User> _signInManager;

        public DashboardController(SignInManager<User> signInManager)
        {
            _signInManager = signInManager;
        }

        // الصفحة الرئيسية
        public IActionResult Index()
        {
            return View();
        }

        // Settings
        public IActionResult Settings()
        {
            return View();
        }

        // Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("ParentLogin", "Account");
        }

    }
}
