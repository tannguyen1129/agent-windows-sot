using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SOTExam.Agent.Service.Models;
using SOTExam.Agent.Service.Services;
using Xunit;

namespace SOTExam.Agent.Service.Tests;

public sealed class HeartbeatWorkerTests
{
    [Fact]
    public async Task ProcessSessionTickAsync_WhenBackendFails_QueuesHeartbeat()
    {
        var backend = new FakeBackendGatewayClient
        {
            HeartbeatResponse = null
        };
        var store = new FakeLocalStore();
        var worker = CreateWorker(backend, store);
        var session = new ActiveSession("sess-1", "dev-1", "https://localhost:5001");

        await worker.ProcessSessionTickAsync(session, CancellationToken.None);

        var queued = Assert.Single(store.Queued);
        Assert.Equal("heartbeat", queued.EventType);
    }

    [Fact]
    public async Task ProcessSessionTickAsync_WhenBackendRecovers_FlushesQueuedEvents()
    {
        var backend = new FakeBackendGatewayClient
        {
            HeartbeatResponse = new BackendHeartbeatResponse(true, DateTimeOffset.UtcNow)
        };
        var store = new FakeLocalStore();
        store.Queued.Add(new QueuedEventItem(
            Id: 1,
            EventType: "heartbeat",
            PayloadJson: """{"examSessionId":"sess-1","deviceId":"dev-1","posture":{"monitorCount":1,"isUserAdmin":false,"vmSuspected":false,"blockedProcesses":[],"runningProcesses":[],"violations":[],"collectedAtUtc":"2026-03-09T00:00:00Z"}}""",
            RetryCount: 0,
            NextRetryAt: DateTimeOffset.UtcNow.AddSeconds(-1)));

        var worker = CreateWorker(backend, store);
        var session = new ActiveSession("sess-1", "dev-1", "https://localhost:5001");

        await worker.ProcessSessionTickAsync(session, CancellationToken.None);

        Assert.DoesNotContain(store.Queued, x => x.Id == 1);
        Assert.True(backend.HeartbeatCallCount >= 2); // one live heartbeat + one flush heartbeat
    }

    private static HeartbeatWorker CreateWorker(FakeBackendGatewayClient backend, FakeLocalStore store)
    {
        var options = Options.Create(new AgentOptions
        {
            AgentKey = "agent-key",
            EventFlushBatchSize = 20,
            Policy = new PolicySettings()
        });
        var runtime = new RuntimePolicyState(new PolicySettings());
        return new HeartbeatWorker(
            backend,
            new ActiveSessionState(),
            new PostureService(new NullLogger<PostureService>()),
            new PolicyService(),
            runtime,
            store,
            options,
            new NullLogger<HeartbeatWorker>());
    }

    private sealed class FakeBackendGatewayClient : IBackendGatewayClient
    {
        public BackendHeartbeatResponse? HeartbeatResponse { get; set; }
        public int HeartbeatCallCount { get; private set; }

        public Task<BackendHandshakeResponse?> SendHandshakeAsync(string backendBaseUrl, string agentKey, BackendHandshakeRequest request, CancellationToken cancellationToken)
            => Task.FromResult<BackendHandshakeResponse?>(null);

        public Task<BackendHeartbeatResponse?> SendHeartbeatAsync(string backendBaseUrl, string agentKey, BackendHeartbeatRequest request, CancellationToken cancellationToken)
        {
            HeartbeatCallCount++;
            return Task.FromResult(HeartbeatResponse);
        }

        public Task<bool> SendFinishAsync(string backendBaseUrl, string examId, string agentKey, object payload, CancellationToken cancellationToken)
            => Task.FromResult(true);

        public Task<BackendPolicyResponse?> GetPolicyAsync(string backendBaseUrl, string examSessionId, string agentKey, CancellationToken cancellationToken)
            => Task.FromResult<BackendPolicyResponse?>(null);
    }

    private sealed class FakeLocalStore : ILocalStore
    {
        public List<QueuedEventItem> Queued { get; } = [];

        public Task InitializeAsync(AgentOptions options, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task UpsertActiveSessionAsync(ActiveSession session, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<ActiveSession?> GetLatestActiveSessionAsync(CancellationToken cancellationToken) => Task.FromResult<ActiveSession?>(null);
        public Task MarkSessionFinishedAsync(string examSessionId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task EnqueueEventAsync(string eventType, string payloadJson, DateTimeOffset nextRetryAt, CancellationToken cancellationToken)
        {
            var id = Queued.Count == 0 ? 1 : Queued.Max(x => x.Id) + 1;
            Queued.Add(new QueuedEventItem(id, eventType, payloadJson, 0, nextRetryAt));
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<QueuedEventItem>> GetDueEventsAsync(string eventType, int limit, DateTimeOffset nowUtc, CancellationToken cancellationToken)
        {
            var due = Queued
                .Where(x => x.EventType == eventType && x.NextRetryAt <= nowUtc)
                .Take(limit)
                .ToArray();
            return Task.FromResult<IReadOnlyList<QueuedEventItem>>(due);
        }

        public Task DeleteQueuedEventAsync(long id, CancellationToken cancellationToken)
        {
            Queued.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }

        public Task RescheduleQueuedEventAsync(long id, int retryCount, DateTimeOffset nextRetryAt, CancellationToken cancellationToken)
        {
            var idx = Queued.FindIndex(x => x.Id == id);
            if (idx >= 0)
            {
                var q = Queued[idx];
                Queued[idx] = q with { RetryCount = retryCount, NextRetryAt = nextRetryAt };
            }
            return Task.CompletedTask;
        }

        public Task SavePolicyCacheAsync(CachedPolicyRecord policyRecord, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<CachedPolicyRecord?> GetPolicyCacheAsync(CancellationToken cancellationToken) => Task.FromResult<CachedPolicyRecord?>(null);
    }
}
