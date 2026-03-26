using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Domain.Entities;
using Ulgen.Infra.Data.Contexts;

namespace Ulgen.Infra.Data.Repositories
{
    public class RawLogRepository : Repository<RawLog>, IRawLogService
    {
        public RawLogRepository(UlgenDbContext context) : base(context)
        {
        }
    }
}
