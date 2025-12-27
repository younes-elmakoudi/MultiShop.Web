using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MultiShop.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        // ========================
        // LOGIN - GET
        // ========================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ========================
        // LOGIN - POST
        // ========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Email et mot de passe requis";
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: true, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // Vérifier si l'utilisateur est admin
                    var roles = await _userManager.GetRolesAsync(user);

                    if (roles.Contains("Admin"))
                    {
                        TempData["Success"] = $"Bienvenue Admin {user.Email} !";
                        return RedirectToAction("Index", "Admin");
                    }
                    else
                    {
                        TempData["Success"] = $"Bienvenue {user.Email} !";
                        return RedirectToAction("Index", "Home");
                    }
                }
            }

            TempData["Error"] = "Email ou mot de passe incorrect";
            return View();
        }

        // ========================
        // REGISTER - GET
        // ========================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ========================
        // REGISTER - POST
        // ========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string email, string password, string confirmPassword)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Tous les champs sont requis";
                return View();
            }

            if (password != confirmPassword)
            {
                TempData["Error"] = "Les mots de passe ne correspondent pas";
                return View();
            }

            var user = new IdentityUser
            {
                UserName = email,
                Email = email
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
                TempData["Success"] = "Inscription réussie ! Vous pouvez maintenant vous connecter.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                TempData["Error"] = error.Description;
            }

            return View();
        }

        // ========================
        // LOGOUT
        // ========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["Success"] = "Déconnexion réussie !";
            return RedirectToAction("Index", "Home");
        }
    }
}
