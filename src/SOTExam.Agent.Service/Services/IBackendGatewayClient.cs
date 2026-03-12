using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public interface IBackendGatewayClient
{
    Task<BackendHandshakeResponse?> SendHandshakeAsync(
        string backendBaseUrl,
        string agentKey,
        BackendHandshakeRequest request,
        CancellationToken cancellationToken);

    Task<BackendHeartbeatResponse?> SendHeartbeatAsync(
        string backendBaseUrl,
        string agentKey,
        BackendHeartbeatRequest request,
        CancellationToken cancellationToken);

    Task<bool> SendFinishAsync(
        string backendBaseUrl,
        string examId,
        string agentKey,
        object payload,
        CancellationToken cancellationToken);

    Task<BackendPolicyResponse?> GetPolicyAsync(
        string backendBaseUrl,
        string examSessionId,
        string agentKey,
        CancellationToken cancellationToken);
}
