using EvaluacionTecnica.Data.Entities;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Business.Services
{
    public interface IAuthService
    {
        Task<Usuario> LoginAsync(string username, string password);
    }
}
