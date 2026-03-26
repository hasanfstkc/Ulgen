using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Interfaces;
using Ulgen.Core.Domain.Interfaces;
using Ulgen.Infra.Data.Contexts;
using Ulgen.Infra.Data.Persistence;
using Ulgen.Infra.Data.Repositories;
namespace Ulgen.Infra.Data
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<UlgenDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection")
                ));
            services.AddNpgsqlDataSource(configuration.GetConnectionString("DefaultConnection")!);
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IEntityService, EntityRepository>();
            services.AddScoped<IEntityPropertyService, EntityPropertyRepository>();
            services.AddScoped<IEntityRelationService, EntityRelationRepository>();
            services.AddScoped<IScrapedDataService, ScrapedDataRepository>();
            services.AddScoped<IRawPersister, NpgsqlRawPersister>();
            services.AddScoped<IRawLogService, RawLogRepository>();
            return services;
        }
    }
}