using Microsoft.Extensions.Options;
using SOTExam.Agent.Service.Models;
using System.Text.Json;

namespace SOTExam.Agent.Service.Services;

public sealed class BootstrapWorker : IHostedService
{
    private readonly ILocalStore _localStore;
    private readonly ActiveSessionState _activeSessionState;
    private readonly RuntimePolicyState _runtimePolicyState;
    private readonly AgentOptions _options;
    private readonly ILogger<BootstrapWorker> _logger;

    public BootstrapWorker(
        ILocalStore localStore,
        ActiveSessionState activeSessionState,
        RuntimePolicyState runtimePolicyState,
        IOptions<AgentOptions> options,
        ILogger<BootstrapWorker> logger)
    {
        _localStore = localStore;
        _activeSessionState = activeSessionState;
        _runtimePolicyState = runtimePolicyState;
        _options = options.Value;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _localStore.InitializeAsync(_options, cancellationToken);

        var recovered = await _localStore.GetLatestActiveSessionAsync(cancellationToken);
        if (recovered is not null)
        {
            _activeSessionState.Update(recovered);
            _logger.LogInformation("Recovered active session from DB: {ExamSessionId}", recovered.ExamSessionId);
        }

        var cached = await _localStore.GetPolicyCacheAsync(cancellationToken);
        if (cached is not null)
        {
            try
            {
                var policy = JsonSerializer.Deserialize<PolicySettings>(cached.PolicyJson);
                if (policy is not null)
                {
                    _runtimePolicyState.Update(policy, cached.PolicyVersion);
                    _logger.LogInformation("Loaded cached policy version {PolicyVersion}", cached.PolicyVersion);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse cached policy.");
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
