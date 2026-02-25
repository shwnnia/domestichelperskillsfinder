using DomesticHelperSkillsFinder.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DomesticHelperSkillsFinder.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // -------------------
        // LOGIN (GET)
        // -------------------
        [HttpGet]
        public IActionResult Login()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                return RedirectToDashboard();
            }

            return View();
        }

        // -------------------
        // LOGIN (POST)
        // -------------------
        [HttpPost]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ViewBag.Error = "Please enter email and password";
                return View();
            }

            var user = await _userManager.FindByEmailAsync(Email);
            if (user == null)
            {
                ViewBag.Error = "User not found";
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(user, Password, false, false);

            if (!result.Succeeded)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            return RedirectToDashboard();
        }

        // -------------------
        // REGISTER (GET)
        // -------------------
        [HttpGet]
        public IActionResult Register()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                return RedirectToDashboard();
            }

            return View();
        }

        // -------------------
        // REGISTER (POST)
        // -------------------
        [HttpPost]
        public async Task<IActionResult> Register(
            string FirstName,
            string LastName,
            string Email,
            string Password,
            string ConfirmPassword,
            string UserRole) // must match name="UserRole" in form
        {
            if (string.IsNullOrWhiteSpace(FirstName) ||
                string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ViewBag.Error = "Please fill all fields";
                return View();
            }

            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match";
                return View();
            }

            if (await _userManager.FindByEmailAsync(Email) != null)
            {
                ViewBag.Error = "Email already exists";
                return View();
            }

            // FIRST USER = ADMIN
            if (!_userManager.Users.Any())
            {
                UserRole = "Admin";
            }

            if (string.IsNullOrEmpty(UserRole))
            {
                ViewBag.Error = "Please choose a role";
                return View();
            }

            // Ensure role exists
            if (!await _roleManager.RoleExistsAsync(UserRole))
            {
                await _roleManager.CreateAsync(new IdentityRole(UserRole));
            }

            // Generate unique username
            string username = FirstName;
            while (await _userManager.FindByNameAsync(username) != null)
            {
                username = FirstName + new Random().Next(100, 999);
            }

            var user = new ApplicationUser
            {
                UserName = username,
                Email = Email,
                FirstName = FirstName,
                LastName = LastName
            };

            var result = await _userManager.CreateAsync(user, Password);

            if (!result.Succeeded)
            {
                ViewBag.Error = string.Join(", ", result.Errors.Select(e => e.Description));
                return View();
            }

            await _userManager.AddToRoleAsync(user, UserRole);

            return RedirectToAction("Login");
        }

        // -------------------
        // LOGOUT
        // -------------------
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // -------------------
        // HELPER: Redirect user by role
        // -------------------
        private IActionResult RedirectToDashboard()
        {
            if (User?.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Index", "Home");
            }

            if (User.IsInRole("Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (User.IsInRole("Employer"))
                return RedirectToAction("Dashboard", "Employer");

            if (User.IsInRole("Helper"))
                return RedirectToAction("Dashboard", "Helper");

            return RedirectToAction("Index", "Home");
        }


        // -------------------
// FORGOT PASSWORD (GET)
// -------------------
[HttpGet]
public IActionResult ForgotPassword()
{
    if (User?.Identity?.IsAuthenticated == true)
    {
        return RedirectToDashboard();
    }
    return View();
}

// -------------------
// FORGOT PASSWORD (POST)
// -------------------
[HttpPost]
public async Task<IActionResult> ForgotPassword(string Email)
{
    if (string.IsNullOrWhiteSpace(Email))
    {
        ViewBag.Error = "Please enter your email";
        return View();
    }

    var user = await _userManager.FindByEmailAsync(Email);
    if (user == null)
    {
        // To prevent account enumeration
        ViewBag.Message = "If this email exists, a reset link will be sent.";
        return View();
    }

    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
    var resetLink = Url.Action("ResetPassword", "Account", new { email = Email, token }, Request.Scheme);

    // TODO: Send `resetLink` via Email
    ViewBag.Message = $"Reset link (for testing): {resetLink}";

    return View();
}

// -------------------
// RESET PASSWORD (GET)
// -------------------
[HttpGet]
public IActionResult ResetPassword(string email, string token)
{
    if (User?.Identity?.IsAuthenticated == true)
    {
        return RedirectToDashboard();
    }

    if (email == null || token == null)
    {
        return BadRequest("Invalid password reset token");
    }

    var model = new ResetPasswordModel { Email = email, Token = token };
    return View(model);
}

// -------------------
// RESET PASSWORD (POST)
// -------------------
[HttpPost]
public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    var user = await _userManager.FindByEmailAsync(model.Email);
    if (user == null)
    {
        ViewBag.Message = "Password reset successful";
        return View();
    }

    var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
    if (!result.Succeeded)
    {
        ViewBag.Error = string.Join(", ", result.Errors.Select(e => e.Description));
        return View(model);
    }

    ViewBag.Message = "Password reset successful. You can now login.";
    return View();
}












    }
}

