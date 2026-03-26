using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Orchestrators;

namespace Ulgen.Api.HostedServices
{
    public class SematicHostedService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        readonly ILogger<SematicHostedService> _logger;
        public SematicHostedService(IServiceProvider sp, ILogger<SematicHostedService> logger)
        {
            _sp = sp;
            _logger = logger;
        }
        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _sp.CreateScope();
                    var ruleProvider = scope.ServiceProvider.GetRequiredService<IIngestionRulesProvider>();
                    var rules = await ruleProvider.GetAsync(stoppingToken);
                    if (!rules.Core.StartWhenProgramStartsSemantic)
                    {
                        _logger.LogInformation("Semantic Hosted Service is disabled. To enable, set 'Core:StartWhenProgramStartsSemantic' to true in the ingestion rules.");
                        return;
                    }
                    var semanticService = scope.ServiceProvider.GetRequiredService<SemanticOrchestrator>();
                    _logger.LogInformation("Semantic ingestion batch starting...");
                    await semanticService.RunAsync(stoppingToken);
                    _logger.LogInformation("Semantic ingestion batch completed. Waiting for next cycle.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Semantic Hosted Service error occurred.");
                }
                finally
                {
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }
    }
}
