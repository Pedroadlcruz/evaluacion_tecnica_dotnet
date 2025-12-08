using EvaluacionTecnica.Data.Entities;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Data.Repositories
{
    public interface IUsuarioRepository : IGenericRepository<Usuario>
    {
        Task<Usuario> GetByUsernameAsync(string username);
    }
}
