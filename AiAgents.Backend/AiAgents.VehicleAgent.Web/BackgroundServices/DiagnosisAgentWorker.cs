using AiAgents.Application.Services;

namespace AiAgents.Web.BackgroundServices;

/// <summary>
/// Background worker that continuously runs the agent loop.
/// Executes Sense → Think → Act → Learn cycle.
/// NO BUSINESS LOGIC - just loop + delay management.
/// </summary>
public sealed class DiagnosisAgentWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DiagnosisAgentWorker> _logger;
    private readonly int _tickDelayMilliseconds;

    public DiagnosisAgentWorker(
        IServiceProvider serviceProvider,
        ILogger<DiagnosisAgentWorker> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _tickDelayMilliseconds = configuration.GetValue<int>("AgentSettings:TickDelayMilliseconds", 1000);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Diagnosis Agent Worker starting...");

        // Wait a bit for app to fully start
        await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);

        _logger.LogInformation("Diagnosis Agent Worker running. Tick delay: {Delay}ms", _tickDelayMilliseconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Create scope for each tick (scoped services)
                using var scope = _serviceProvider.CreateScope();
                var runner = scope.ServiceProvider.GetRequiredService<DiagnosisAgentRunner>();

                // Execute ONE agent step
                var result = await runner.StepAsync(stoppingToken);

                if (result == null)
                {
                    // No work available - delay before next check
                    _logger.LogDebug("No pending cases. Waiting {Delay}ms...", _tickDelayMilliseconds);
                    await Task.Delay(_tickDelayMilliseconds, stoppingToken);
                }
                else
                {
                    // Work completed - log result
                    _logger.LogInformation(
                        "Processed case {CaseId}: {InitialStatus} → {FinalStatus}. " +
                        "Faults: {Faults}, Recommendations: {Recommendations}, Risk: {Risk}, Duration: {Duration}ms",
                        result.CaseId,
                        result.InitialStatus,
                        result.FinalStatus,
                        result.FaultsIdentified,
                        result.RecommendationsGenerated,
                        result.OverallRisk,
                        result.ProcessingDuration.TotalMilliseconds);

                    // Short delay between successful processing
                    await Task.Delay(100, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected during shutdown
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in agent processing loop");

                // Delay before retry on error
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        _logger.LogInformation("Diagnosis Agent Worker stopping...");
    }
}