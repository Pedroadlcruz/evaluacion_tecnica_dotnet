using EvaluacionTecnica.Business.Services;
using EvaluacionTecnica.Presentation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Presentation.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginApiController : ControllerBase
    {
        private readonly IAuthService _authService;

        public LoginApiController(IAuthService authService)
        {
            _authService = authService;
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
                return Unauthorized(new { message = "Usuario o contraseña inválidos" });
            }

            return Ok(new
            {
                message = "Login exitoso",
                user = new
                {
                    user.Id,
                    user.Usuario_Nombre,
                    user.Nombre,
                    user.Apellido,
                    Role = user.Role?.Nombre
                }
            });
        }
    }
}
