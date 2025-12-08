using EvaluacionTecnica.Business.Services;
using EvaluacionTecnica.Presentation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Presentation.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginApiController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<LoginApiController> _logger;

        public LoginApiController(IAuthService authService, ILogger<LoginApiController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _authService.LoginAsync(model.Usuario_Nombre, model.Contrasena);
            if (user == null)
            {
                _logger.LogWarning("Login failed for user {Username}", model.Usuario_Nombre);
                return Unauthorized(new { message = "Credenciales inválidas" });
            }

            _logger.LogInformation("Login API exitoso para usuario {Username}", user.Usuario_Nombre);
            return Ok(new
            {
                message = "Login exitoso",
                user = new
                {
                    user.Id,
                    user.Usuario_Nombre,
                    Role = user.Role?.Nombre
                }
            });
        }
    }
}
