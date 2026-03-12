using Microsoft.Extensions.Options;
using SOTExam.Agent.Service.Models;
using System.Text.Json;

namespace SOTExam.Agent.Service.Services;

public sealed class PolicySyncService
{
    private readonly AgentOptions _options;
    private readonly RuntimePolicyState _runtimePolicyState;
    private readonly IBackendGatewayClient _backendGatewayClient;
    private readonly ILocalStore _localStore;
    private readonly ILogger<PolicySyncService> _logger;

    public PolicySyncService(
        IOptions<AgentOptions> options,
        RuntimePolicyState runtimePolicyState,
        IBackendGatewayClient backendGatewayClient,
        ILocalStore localStore,
        ILogger<PolicySyncService> logger)
    {
        _options = options.Value;
        _runtimePolicyState = runtimePolicyState;
        _backendGatewayClient = backendGatewayClient;
        _localStore = localStore;
        _logger = logger;
    }

    public async Task<bool> SyncOnceAsync(ActiveSession session, CancellationToken cancellationToken)
    {
        var response = await _backendGatewayClient.GetPolicyAsync(
            session.BackendBaseUrl,
            session.ExamSessionId,
            _options.AgentKey,
            cancellationToken);

        if (response is null)
        {
            return false;
        }

        _runtimePolicyState.Update(response.Policy, response.PolicyVersion);
        var json = JsonSerializer.Serialize(response.Policy);
        await _localStore.SavePolicyCacheAsync(
            new CachedPolicyRecord(response.PolicyVersion, json, DateTimeOffset.UtcNow),
            cancellationToken);

        _logger.LogInformation("Runtime policy updated to version {PolicyVersion}", response.PolicyVersion);
        return true;
    }
}
