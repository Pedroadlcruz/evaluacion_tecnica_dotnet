using EvaluacionTecnica.Business.Services;
using EvaluacionTecnica.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Presentation.Controllers
{
    [Authorize]
    public class UsuariosController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IRoleService _roleService;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(IUsuarioService usuarioService, IRoleService roleService, ILogger<UsuariosController> logger)
        {
            _usuarioService = usuarioService;
            _roleService = roleService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _usuarioService.GetAllUsuariosAsync();
            return View(usuarios);
        }

        public async Task<IActionResult> Create()
        {
            var roles = await _roleService.GetAllRolesAsync();
            ViewData["RoleId"] = new SelectList(roles, "Id", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _usuarioService.CreateUsuarioAsync(usuario);
                    _logger.LogInformation("Usuario creado: {Username}", usuario.Usuario_Nombre);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el usuario. Verifica datos duplicados o relaciones.");
                    _logger.LogWarning("Error al crear usuario {Username}", usuario.Usuario_Nombre);
                }
            }
            var roles = await _roleService.GetAllRolesAsync();
            ViewData["RoleId"] = new SelectList(roles, "Id", "Nombre", usuario.RoleId);
            return View(usuario);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _usuarioService.GetUsuarioByIdAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            usuario.Contrasena = string.Empty;
            var roles = await _roleService.GetAllRolesAsync();
            ViewData["RoleId"] = new SelectList(roles, "Id", "Nombre", usuario.RoleId);
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _usuarioService.UpdateUsuarioAsync(usuario);
                    _logger.LogInformation("Usuario actualizado: {UserId}", usuario.Id);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo actualizar el usuario. Verifica datos duplicados o relaciones.");
                    _logger.LogWarning("Error al actualizar usuario {UserId}", usuario.Id);
                }
            }
            var roles = await _roleService.GetAllRolesAsync();
            ViewData["RoleId"] = new SelectList(roles, "Id", "Nombre", usuario.RoleId);
            return View(usuario);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _usuarioService.GetUsuarioByIdAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _usuarioService.DeleteUsuarioAsync(id);
                _logger.LogInformation("Usuario eliminado: {UserId}", id);
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo eliminar el usuario porque está siendo utilizado.");
                _logger.LogWarning("Error al eliminar usuario {UserId}", id);
                var usuario = await _usuarioService.GetUsuarioByIdAsync(id);
                return View("Delete", usuario);
            }
        }
    }
}
