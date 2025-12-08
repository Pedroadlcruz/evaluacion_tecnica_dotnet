using EvaluacionTecnica.Data.Context;
using EvaluacionTecnica.Data.Entities;

namespace EvaluacionTecnica.Data.Repositories
{
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
