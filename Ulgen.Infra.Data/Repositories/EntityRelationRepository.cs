using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Domain.Entities;
using Ulgen.Infra.Data.Contexts;

namespace Ulgen.Infra.Data.Repositories
{
    public class EntityRelationRepository : Repository<EntityRelation>, IEntityRelationService
    {
        public EntityRelationRepository(UlgenDbContext context) : base(context)
        {
        }
    }
}