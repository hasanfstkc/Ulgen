using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Orchestrators;
namespace Ulgen.Api.HostedServices
{
    public class FileIngestionHostedService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        readonly ILogger<FileIngestionHostedService> _logger;
        public FileIngestionHostedService(IServiceProvider sp, ILogger<FileIngestionHostedService> logger)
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
                    var rules = await ruleProvider.GetAsync(stoppingToken);
                    if (!rules.Core.StartWhenProgramStartsFiles)
                    {
                        _logger.LogInformation("File Scraper is configured to not start when program starts. Exiting.");
                        return;
                    }
                    var fileOrchestrator = scope.ServiceProvider.GetRequiredService<FileIngestionOrchestrator>();
                    _logger.LogInformation("File ingestion batch starting...");
                    await fileOrchestrator.RunAsync(stoppingToken);
                    _logger.LogInformation("File ingestion batch completed. Waiting for next cycle.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "File Scraper error occurred.");
                }
                finally
                {
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }
    }
}