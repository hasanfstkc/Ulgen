using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Domain.Entities;
using Ulgen.Infra.Data.Contexts;
namespace Ulgen.Infra.Data.Repositories
{
    public class EntityRepository : Repository<Entity>, IEntityService
    {
        public EntityRepository(UlgenDbContext context) : base(context)
        {
        }
    }
}