using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Orchestrators;

namespace Ulgen.Api.HostedServices
{
    public class SeedScrapeHostedService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly ILogger<SeedScrapeHostedService> _logger;
        public SeedScrapeHostedService(IServiceProvider sp, ILogger<SeedScrapeHostedService> logger)
        {
            _sp = sp;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _sp.CreateScope();
                    var ruleProvider = scope.ServiceProvider.GetRequiredService<IIngestionRulesProvider>();
                    var rules =  await ruleProvider.GetAsync(stoppingToken);
                    if (!rules.Core.StartWhenProgramStarts) 
                    {
                        _logger.LogInformation("Scraper is configured to not start when program starts. Exiting.");
                        return;
                    }
                    var orchestrator = scope.ServiceProvider.GetRequiredService<SeedScrapeOrchestrator>();
                    _logger.LogInformation("Scraping batch starting...");
                    await orchestrator.RunOnceAsync(stoppingToken);
                    _logger.LogInformation("Scraping batch completed. Waiting for next cycle.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Scraper error occurred.");
                }
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
