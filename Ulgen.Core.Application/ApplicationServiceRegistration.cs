using Microsoft.Extensions.DependencyInjection;
using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Adapters;
using Ulgen.Core.Application.Pipelines.Ingestion.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Orchestrators;
using Ulgen.Core.Application.Pipelines.Ingestion.Services;
using Ulgen.Core.Application.Services;
namespace Ulgen.Core.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddSingleton<ContentHashService>();
            services.AddScoped<SemanticOrchestrator>();
            services.AddScoped<SeedScrapeOrchestrator>();
            services.AddScoped<FileIngestionOrchestrator>();
            services.AddScoped<FileSourceAdapter>();
            services.AddScoped<IIngestionPipe, XmlIngestionPipe>();
            services.AddScoped<IContentParser, AngleSharpParser>();
            services.AddScoped<ITokenizer, FastTokenizer>();
            services.AddScoped<ITextSegmenter, TextSegmenter>();
            services.AddSingleton<IAbbreviationProvider, StaticAbbreviationProvider>();
            return services;
        }
    }
}