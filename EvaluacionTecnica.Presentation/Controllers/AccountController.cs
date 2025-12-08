using EvaluacionTecnica.Business.Services;
using EvaluacionTecnica.Presentation.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Presentation.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAuthService authService, ILogger<AccountController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _authService.LoginAsync(model.Usuario_Nombre, model.Contrasena);
                if (user != null)
                {
                    _logger.LogInformation("Login exitoso para usuario {Username}", model.Usuario_Nombre);
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Usuario_Nombre),
                        new Claim(ClaimTypes.Role, user.Role?.Nombre ?? "User"),
                        new Claim("FullName", $"{user.Nombre} {user.Apellido}")
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties();

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Usuario o contraseña inválidos.");
                _logger.LogWarning("Login fallido para usuario {Username}", model.Usuario_Nombre);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("Logout ejecutado para usuario {Username}", User?.Identity?.Name);
            return RedirectToAction("Login", "Account");
        }
    }
}
