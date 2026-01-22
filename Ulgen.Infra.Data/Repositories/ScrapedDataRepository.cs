using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Domain.Entities;
using Ulgen.Infra.Data.Contexts;

namespace Ulgen.Infra.Data.Repositories
{
    public class ScrapedDataRepository : Repository<ScrapedData>, IScrapedDataService
    {
        public ScrapedDataRepository(UlgenDbContext context) : base(context)
        {
        }
    }
}