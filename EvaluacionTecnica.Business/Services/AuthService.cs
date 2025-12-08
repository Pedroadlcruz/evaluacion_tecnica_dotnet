using EvaluacionTecnica.Data.Entities;
using EvaluacionTecnica.Data.Repositories;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public AuthService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Usuario> LoginAsync(string username, string password)
        {
            var user = await _usuarioRepository.GetByUsernameAsync(username);
            
            if (user == null)
                return null;

            // In a real application, passwords should be hashed.
            // For this evaluation, we are comparing plain text as requested (implied by "Contrasena (string)").
            // If hashing was required, we would verify the hash here.
            if (user.Contrasena != password)
                return null;

            return user;
        }
    }
}
