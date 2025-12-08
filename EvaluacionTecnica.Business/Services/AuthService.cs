using EvaluacionTecnica.Data.Entities;
using EvaluacionTecnica.Data.Repositories;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public AuthService(IUsuarioRepository usuarioRepository, IPasswordHasher<Usuario> passwordHasher)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Usuario> LoginAsync(string username, string password)
        {
            var user = await _usuarioRepository.GetByUsernameAsync(username);
            
            if (user == null)
                return null;

            try
            {
                var verification = _passwordHasher.VerifyHashedPassword(user, user.Contrasena, password);
                if (verification == PasswordVerificationResult.Failed)
                    return null;

                if (verification == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    user.Contrasena = _passwordHasher.HashPassword(user, password);
                    await _usuarioRepository.UpdateAsync(user);
                }
            }
            catch (FormatException)
            {
                // Transitional path: legacy plain-text stored password
                if (user.Contrasena != password)
                    return null;

                user.Contrasena = _passwordHasher.HashPassword(user, password);
                await _usuarioRepository.UpdateAsync(user);
            }

            return user;
        }
    }
}
