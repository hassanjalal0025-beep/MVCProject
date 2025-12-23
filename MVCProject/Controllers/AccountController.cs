using Microsoft.AspNetCore.Mvc;
using MVCProject.Services;
using MVCProject.ViewModel;

namespace MVCProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountService _accountService;

        public AccountController(AccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            bool isValid = await _accountService.LoginAsync(viewModel);
            if (isValid)
            {
                TempData["LoginSuccess"] = "Welcome!";
                return RedirectToAction("Index", "Home");
            }

            viewModel.ErrorMessage = "Invalid username or password.";
            return View(viewModel);
        }

        public IActionResult Logout()
        {
            TempData["LogoutSuccess"] = "You have been logged out.";
            return RedirectToAction("Login");
        }
    }
}