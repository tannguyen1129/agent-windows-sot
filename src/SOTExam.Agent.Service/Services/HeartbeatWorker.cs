using Microsoft.Extensions.Options;
using SOTExam.Agent.Service.Models;
using System.Text.Json;

namespace SOTExam.Agent.Service.Services;

public sealed class HeartbeatWorker : BackgroundService
{
    private readonly IBackendGatewayClient _backendGatewayClient;
    private readonly ActiveSessionState _activeSessionState;
    private readonly PostureService _postureService;
    private readonly PolicyService _policyService;
    private readonly RuntimePolicyState _runtimePolicyState;
    private readonly ILocalStore _localStore;
    private readonly AgentOptions _options;
    private readonly ILogger<HeartbeatWorker> _logger;

    public HeartbeatWorker(
        IBackendGatewayClient backendGatewayClient,
        ActiveSessionState activeSessionState,
        PostureService postureService,
        PolicyService policyService,
        RuntimePolicyState runtimePolicyState,
        ILocalStore localStore,
        IOptions<AgentOptions> options,
        ILogger<HeartbeatWorker> logger)
    {
        _backendGatewayClient = backendGatewayClient;
        _activeSessionState = activeSessionState;
        _postureService = postureService;
        _policyService = policyService;
        _runtimePolicyState = runtimePolicyState;
        _localStore = localStore;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var policyInterval = _runtimePolicyState.GetSnapshot().Policy.HeartbeatIntervalSec > 0
            ? _runtimePolicyState.GetSnapshot().Policy.HeartbeatIntervalSec
            : _options.HeartbeatIntervalSec;
        var intervalSec = Math.Max(10, policyInterval);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(intervalSec));

        _logger.LogInformation("Heartbeat worker started. Interval={IntervalSec}s", intervalSec);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var session = _activeSessionState.Current;
            if (session is null)
            {
                continue;
            }

            try
            {
                await ProcessSessionTickAsync(session, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Heartbeat tick failed.");
            }
        }
    }

    public async Task ProcessSessionTickAsync(ActiveSession session, CancellationToken cancellationToken)
    {
        var rawPosture = _postureService.Collect(_options);
        var policy = _runtimePolicyState.GetSnapshot().Policy;
        var violations = _policyService.EvaluateViolations(rawPosture, policy);
        var posture = rawPosture with { Violations = violations };
        var request = new BackendHeartbeatRequest(session.ExamSessionId, session.DeviceId, posture);
        var response = await _backendGatewayClient.SendHeartbeatAsync(
            session.BackendBaseUrl,
            _options.AgentKey,
            request,
            cancellationToken);

        if (response?.Ok == true)
        {
            _logger.LogDebug("Heartbeat OK. serverTime={ServerTime}", response.ServerTime);
            await FlushQueuedHeartbeatsAsync(session.BackendBaseUrl, cancellationToken);
        }
        else
        {
            await QueueHeartbeatAsync(request, cancellationToken);
        }
    }

    private Task QueueHeartbeatAsync(BackendHeartbeatRequest request, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(request);
        return _localStore.EnqueueEventAsync(
            eventType: "heartbeat",
            payloadJson: payload,
            nextRetryAt: DateTimeOffset.UtcNow.AddSeconds(5),
            cancellationToken: cancellationToken);
    }

    private async Task FlushQueuedHeartbeatsAsync(string backendBaseUrl, CancellationToken cancellationToken)
    {
        var batchSize = Math.Max(1, _options.EventFlushBatchSize);
        var due = await _localStore.GetDueEventsAsync("heartbeat", batchSize, DateTimeOffset.UtcNow, cancellationToken);
        foreach (var item in due)
        {
            BackendHeartbeatRequest? request;
            try
            {
                request = JsonSerializer.Deserialize<BackendHeartbeatRequest>(item.PayloadJson);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Queued heartbeat payload invalid. Dropping id={EventId}", item.Id);
                await _localStore.DeleteQueuedEventAsync(item.Id, cancellationToken);
                continue;
            }

            if (request is null)
            {
                await _localStore.DeleteQueuedEventAsync(item.Id, cancellationToken);
                continue;
            }

            var response = await _backendGatewayClient.SendHeartbeatAsync(
                backendBaseUrl,
                _options.AgentKey,
                request,
                cancellationToken);

            if (response?.Ok == true)
            {
                await _localStore.DeleteQueuedEventAsync(item.Id, cancellationToken);
                continue;
            }

            var retry = item.RetryCount + 1;
            var delaySec = Math.Min(300, (int)Math.Pow(2, Math.Min(8, retry)));
            await _localStore.RescheduleQueuedEventAsync(
                item.Id,
                retry,
                DateTimeOffset.UtcNow.AddSeconds(delaySec),
                cancellationToken);
        }
    }
}
