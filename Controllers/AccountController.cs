using EmployeeDep.Models;
using EmployeeDep.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDep.Controllers
{
    // Real authentication (Register / Login / Logout) using ASP.NET Core Identity.
    // Controllers depend on UserManager/SignInManager (framework abstractions),
    // not on the Identity tables directly - same Dependency Inversion idea as
    // the Repository/UnitOfWork pattern used for Employees/Departments.
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private const string LastLoginCookieKey = "LastLoginDate";

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var user = new ApplicationUser
            {
                UserName = viewModel.UserName,
                Email = viewModel.Email,
                FullName = viewModel.FullName
            };

            var result = await _userManager.CreateAsync(user, viewModel.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Bonus: show the previous login date (stored last time the user logged in).
            ViewBag.LastLoginDate = Request.Cookies[LastLoginCookieKey];

            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.LastLoginDate = Request.Cookies[LastLoginCookieKey];
                return View(viewModel);
            }

            var result = await _signInManager.PasswordSignInAsync(
                viewModel.UserName,
                viewModel.Password,
                viewModel.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // Bonus: remember this login's date/time in a cookie for next time.
                Response.Cookies.Append(
                    LastLoginCookieKey,
                    DateTime.Now.ToString("f"),
                    new CookieOptions { Expires = DateTimeOffset.Now.AddDays(30) });

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid user name or password.");
            ViewBag.LastLoginDate = Request.Cookies[LastLoginCookieKey];
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
