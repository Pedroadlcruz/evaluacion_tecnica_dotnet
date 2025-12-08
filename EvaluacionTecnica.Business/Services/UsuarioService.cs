using EvaluacionTecnica.Data.Entities;
using EvaluacionTecnica.Data.Repositories;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Business.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public UsuarioService(IUsuarioRepository usuarioRepository, IPasswordHasher<Usuario> passwordHasher)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<Usuario>> GetAllUsuariosAsync()
        {
            return await _usuarioRepository.GetAllAsync();
        }

        public async Task<Usuario> GetUsuarioByIdAsync(int id)
        {
            return await _usuarioRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateUsuarioAsync(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Contrasena)) return false;
            usuario.Contrasena = _passwordHasher.HashPassword(usuario, usuario.Contrasena);
            return await _usuarioRepository.CreateAsync(usuario);
        }

        public async Task<bool> UpdateUsuarioAsync(Usuario usuario)
        {
            var existing = await _usuarioRepository.GetByIdAsync(usuario.Id);
            if (existing == null) return false;

            existing.RoleId = usuario.RoleId;
            existing.Nombre = usuario.Nombre;
            existing.Apellido = usuario.Apellido;
            existing.Cedula = usuario.Cedula;
            existing.Usuario_Nombre = usuario.Usuario_Nombre;
            existing.Fecha_Nacimiento = usuario.Fecha_Nacimiento;

            if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
            {
                existing.Contrasena = _passwordHasher.HashPassword(existing, usuario.Contrasena);
            }

            return await _usuarioRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteUsuarioAsync(int id)
        {
            return await _usuarioRepository.DeleteAsync(id);
        }
    }
}
