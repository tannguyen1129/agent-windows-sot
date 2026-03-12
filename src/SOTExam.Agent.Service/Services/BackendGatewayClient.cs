using System.Net.Http.Json;
using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public sealed class BackendGatewayClient : IBackendGatewayClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BackendGatewayClient> _logger;

    public BackendGatewayClient(HttpClient httpClient, ILogger<BackendGatewayClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<BackendHandshakeResponse?> SendHandshakeAsync(
        string backendBaseUrl,
        string agentKey,
        BackendHandshakeRequest request,
        CancellationToken cancellationToken)
    {
        var endpoint = $"{backendBaseUrl.TrimEnd('/')}/api/agent/handshake";
        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("x-agent-key", agentKey);

        var response = await _httpClient.SendAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError(
                "Handshake gateway call failed. Status={StatusCode} Body={Body}",
                (int)response.StatusCode,
                body);
            return null;
        }

        return await response.Content.ReadFromJsonAsync<BackendHandshakeResponse>(cancellationToken: cancellationToken);
    }

    public async Task<BackendHeartbeatResponse?> SendHeartbeatAsync(
        string backendBaseUrl,
        string agentKey,
        BackendHeartbeatRequest request,
        CancellationToken cancellationToken)
    {
        var endpoint = $"{backendBaseUrl.TrimEnd('/')}/api/agent/heartbeat";
        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("x-agent-key", agentKey);

        var response = await _httpClient.SendAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning(
                "Heartbeat call failed. Status={StatusCode} Body={Body}",
                (int)response.StatusCode,
                body);
            return null;
        }

        return await response.Content.ReadFromJsonAsync<BackendHeartbeatResponse>(cancellationToken: cancellationToken);
    }

    public async Task<bool> SendFinishAsync(
        string backendBaseUrl,
        string examId,
        string agentKey,
        object payload,
        CancellationToken cancellationToken)
    {
        var endpoint = $"{backendBaseUrl.TrimEnd('/')}/api/exams/{examId}/finish";
        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(payload)
        };
        message.Headers.Add("x-agent-key", agentKey);

        var response = await _httpClient.SendAsync(message, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return true;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        _logger.LogWarning(
            "Finish call failed. Status={StatusCode} Body={Body}",
            (int)response.StatusCode,
            body);
        return false;
    }

    public async Task<BackendPolicyResponse?> GetPolicyAsync(
        string backendBaseUrl,
        string examSessionId,
        string agentKey,
        CancellationToken cancellationToken)
    {
        var endpoint = $"{backendBaseUrl.TrimEnd('/')}/api/agent/policy?examSessionId={Uri.EscapeDataString(examSessionId)}";
        using var message = new HttpRequestMessage(HttpMethod.Get, endpoint);
        message.Headers.Add("x-agent-key", agentKey);

        var response = await _httpClient.SendAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogDebug(
                "Policy fetch failed. Status={StatusCode} Body={Body}",
                (int)response.StatusCode,
                body);
            return null;
        }

        return await response.Content.ReadFromJsonAsync<BackendPolicyResponse>(cancellationToken: cancellationToken);
    }
}
