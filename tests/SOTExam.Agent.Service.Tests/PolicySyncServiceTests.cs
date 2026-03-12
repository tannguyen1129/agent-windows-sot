using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SOTExam.Agent.Service.Models;
using SOTExam.Agent.Service.Services;
using Xunit;

namespace SOTExam.Agent.Service.Tests;

public sealed class PolicySyncServiceTests
{
    [Fact]
    public async Task SyncOnceAsync_WhenBackendReturnsPolicy_UpdatesRuntimeAndCache()
    {
        var backend = new FakeBackendGatewayClient
        {
            PolicyResponse = new BackendPolicyResponse(
                "v100",
                new PolicySettings { DisableHotkeys = true, HeartbeatIntervalSec = 12 })
        };
        var store = new FakeLocalStore();
        var runtime = new RuntimePolicyState(new PolicySettings());
        var options = Options.Create(new AgentOptions { AgentKey = "agent-key" });

        var service = new PolicySyncService(
            options,
            runtime,
            backend,
            store,
            new NullLogger<PolicySyncService>());

        var ok = await service.SyncOnceAsync(
            new ActiveSession("sess-1", "dev-1", "https://localhost:5001"),
            CancellationToken.None);

        Assert.True(ok);
        var snapshot = runtime.GetSnapshot();
        Assert.Equal("v100", snapshot.Version);
        Assert.True(snapshot.Policy.DisableHotkeys);
        Assert.NotNull(store.SavedPolicy);
        Assert.Equal("v100", store.SavedPolicy!.PolicyVersion);
    }

    [Fact]
    public async Task SyncOnceAsync_WhenBackendReturnsNull_DoesNotChangeRuntime()
    {
        var backend = new FakeBackendGatewayClient();
        var store = new FakeLocalStore();
        var runtime = new RuntimePolicyState(new PolicySettings { DisableHotkeys = false });
        var options = Options.Create(new AgentOptions { AgentKey = "agent-key" });

        var service = new PolicySyncService(
            options,
            runtime,
            backend,
            store,
            new NullLogger<PolicySyncService>());

        var ok = await service.SyncOnceAsync(
            new ActiveSession("sess-2", "dev-2", "https://localhost:5001"),
            CancellationToken.None);

        Assert.False(ok);
        var snapshot = runtime.GetSnapshot();
        Assert.Equal("local", snapshot.Version);
        Assert.False(snapshot.Policy.DisableHotkeys);
        Assert.Null(store.SavedPolicy);
    }

    private sealed class FakeBackendGatewayClient : IBackendGatewayClient
    {
        public BackendPolicyResponse? PolicyResponse { get; set; }

        public Task<BackendHandshakeResponse?> SendHandshakeAsync(string backendBaseUrl, string agentKey, BackendHandshakeRequest request, CancellationToken cancellationToken)
            => Task.FromResult<BackendHandshakeResponse?>(null);

        public Task<BackendHeartbeatResponse?> SendHeartbeatAsync(string backendBaseUrl, string agentKey, BackendHeartbeatRequest request, CancellationToken cancellationToken)
            => Task.FromResult<BackendHeartbeatResponse?>(null);

        public Task<bool> SendFinishAsync(string backendBaseUrl, string examId, string agentKey, object payload, CancellationToken cancellationToken)
            => Task.FromResult(false);

        public Task<BackendPolicyResponse?> GetPolicyAsync(string backendBaseUrl, string examSessionId, string agentKey, CancellationToken cancellationToken)
            => Task.FromResult(PolicyResponse);
    }

    private sealed class FakeLocalStore : ILocalStore
    {
        public CachedPolicyRecord? SavedPolicy { get; private set; }

        public Task InitializeAsync(AgentOptions options, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task UpsertActiveSessionAsync(ActiveSession session, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<ActiveSession?> GetLatestActiveSessionAsync(CancellationToken cancellationToken) => Task.FromResult<ActiveSession?>(null);
        public Task MarkSessionFinishedAsync(string examSessionId, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task EnqueueEventAsync(string eventType, string payloadJson, DateTimeOffset nextRetryAt, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<IReadOnlyList<QueuedEventItem>> GetDueEventsAsync(string eventType, int limit, DateTimeOffset nowUtc, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<QueuedEventItem>>([]);
        public Task DeleteQueuedEventAsync(long id, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task RescheduleQueuedEventAsync(long id, int retryCount, DateTimeOffset nextRetryAt, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SavePolicyCacheAsync(CachedPolicyRecord policyRecord, CancellationToken cancellationToken)
        {
            SavedPolicy = policyRecord;
            return Task.CompletedTask;
        }

        public Task<CachedPolicyRecord?> GetPolicyCacheAsync(CancellationToken cancellationToken) => Task.FromResult<CachedPolicyRecord?>(SavedPolicy);
    }
}
