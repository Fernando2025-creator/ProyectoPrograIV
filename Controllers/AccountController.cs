using CafeteriaMVC.Data;
using CafeteriaMVC.Models;
using CafeteriaMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CafeteriaMVC.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var resultado = await _signInManager.PasswordSignInAsync(
                modelo.Email.Trim(),
                modelo.Password,
                modelo.RememberMe,
                lockoutOnFailure: true);

            if (resultado.Succeeded)
            {
                _logger.LogInformation("El usuario {Email} inició sesión.", modelo.Email);
                return RedirectToLocal(returnUrl);
            }

            if (resultado.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty,
                    "La cuenta está bloqueada temporalmente por demasiados intentos fallidos. Intenta de nuevo en 15 minutos.");
                return View(modelo);
            }

            ModelState.AddModelError(string.Empty, "Correo electrónico o contraseña incorrectos.");
            return View(modelo);
        }

        [HttpGet]
        public IActionResult Registro()
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new RegistroViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var email = modelo.Email.Trim();
            var existente = await _userManager.FindByEmailAsync(email);
            if (existente is not null)
            {
                ModelState.AddModelError(nameof(RegistroViewModel.Email),
                    "Ya existe una cuenta registrada con este correo electrónico.");
                return View(modelo);
            }

            var usuario = new ApplicationUser
            {
                UserName = email,
                Email = email,
                NombreCompleto = modelo.NombreCompleto.Trim(),
                EmailConfirmed = true
            };

            var resultado = await _userManager.CreateAsync(usuario, modelo.Password);
            if (resultado.Succeeded)
            {
                await _userManager.AddToRoleAsync(usuario, SeedData.RolCliente);
                await _signInManager.SignInAsync(usuario, isPersistent: false);

                TempData["Mensaje"] = $"¡Bienvenido a Café Aurora, {usuario.NombreCompleto}! Tu cuenta de cliente ya está activa.";
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, TraducirError(error));
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["Mensaje"] = "Tu sesión se cerró correctamente. ¡Vuelve pronto!";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        private static string TraducirError(IdentityError error)
        {
            return error.Code switch
            {
                "DuplicateEmail" => "Ya existe una cuenta registrada con este correo electrónico.",
                "DuplicateUserName" => "Ya existe una cuenta registrada con este correo electrónico.",
                "InvalidEmail" => "El correo electrónico no es válido.",
                "PasswordTooShort" => "La contraseña debe tener al menos 8 caracteres.",
                "PasswordRequiresDigit" => "La contraseña debe incluir al menos un número.",
                "PasswordRequiresLower" => "La contraseña debe incluir al menos una letra minúscula.",
                "PasswordRequiresUpper" => "La contraseña debe incluir al menos una letra mayúscula.",
                "PasswordRequiresNonAlphanumeric" => "La contraseña debe incluir al menos un carácter especial (por ejemplo: * ! #).",
                "PasswordRequiresUniqueChars" => "La contraseña debe usar caracteres suficientemente distintos.",
                _ => error.Description
            };
        }
    }
}
