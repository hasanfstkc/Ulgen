using Microsoft.Extensions.DependencyInjection;
using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion;
using Ulgen.Core.Application.Services;
namespace Ulgen.Core.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddSingleton<ContentHashService>();
            services.AddScoped<SeedScrapeOrchestrator>();
            services.AddScoped<IContentParser, AngleSharpParser>();
            services.AddScoped<ITokenizer, FastTokenizer>();
            services.AddScoped<ITextSegmenter, TextSegmenter>();
            services.AddSingleton<IAbbreviationProvider, StaticAbbreviationProvider>();
            services.AddHttpClient<IWikipediaService, WikipediaApiService>();
            return services;
        }
    }
}