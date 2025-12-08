using EvaluacionTecnica.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EvaluacionTecnica.Business.Services
{
    public interface IRoleService
    {
        Task<IEnumerable<Role>> GetAllRolesAsync();
        Task<Role> GetRoleByIdAsync(int id);
        Task<bool> CreateRoleAsync(Role role);
        Task<bool> UpdateRoleAsync(Role role);
        Task<bool> DeleteRoleAsync(int id);
    }
}
