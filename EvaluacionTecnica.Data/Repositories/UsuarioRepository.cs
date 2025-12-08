using EvaluacionTecnica.Data.Context;
using EvaluacionTecnica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Data.Repositories
{
    public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Usuario> GetByUsernameAsync(string username)
        {
            return await _dbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.Usuario_Nombre == username);
        }
        
        // Override GetAll to include Role
        public new async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _dbSet.Include(u => u.Role).ToListAsync();
        }
    }
}
