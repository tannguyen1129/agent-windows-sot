using Microsoft.Extensions.Options;
using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public sealed class PolicySyncWorker : BackgroundService
{
    private readonly AgentOptions _options;
    private readonly ActiveSessionState _activeSessionState;
    private readonly PolicySyncService _policySyncService;
    private readonly ILogger<PolicySyncWorker> _logger;

    public PolicySyncWorker(
        IOptions<AgentOptions> options,
        ActiveSessionState activeSessionState,
        PolicySyncService policySyncService,
        ILogger<PolicySyncWorker> logger)
    {
        _options = options.Value;
        _activeSessionState = activeSessionState;
        _policySyncService = policySyncService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.EnablePolicySync)
        {
            _logger.LogInformation("Policy sync disabled by configuration.");
            return;
        }

        var intervalSec = Math.Max(10, _options.PolicySyncIntervalSec);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(intervalSec));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var session = _activeSessionState.Current;
            if (session is null)
            {
                continue;
            }

            try
            {
                _ = await _policySyncService.SyncOnceAsync(session, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Policy sync tick failed.");
            }
        }
    }
}
