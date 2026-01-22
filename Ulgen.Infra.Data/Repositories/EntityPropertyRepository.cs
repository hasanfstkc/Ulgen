using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Domain.Entities;
using Ulgen.Infra.Data.Contexts;

namespace Ulgen.Infra.Data.Repositories
{
    public class EntityPropertyRepository : Repository<EntityProperty>, IEntityPropertyService
    {
        public EntityPropertyRepository(UlgenDbContext context) : base(context)
        {
        }
    }
}