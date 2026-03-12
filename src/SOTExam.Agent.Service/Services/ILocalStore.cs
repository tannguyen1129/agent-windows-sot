using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public interface ILocalStore
{
    Task InitializeAsync(AgentOptions options, CancellationToken cancellationToken);
    Task UpsertActiveSessionAsync(ActiveSession session, CancellationToken cancellationToken);
    Task<ActiveSession?> GetLatestActiveSessionAsync(CancellationToken cancellationToken);
    Task MarkSessionFinishedAsync(string examSessionId, CancellationToken cancellationToken);
    Task EnqueueEventAsync(string eventType, string payloadJson, DateTimeOffset nextRetryAt, CancellationToken cancellationToken);
    Task<IReadOnlyList<QueuedEventItem>> GetDueEventsAsync(string eventType, int limit, DateTimeOffset nowUtc, CancellationToken cancellationToken);
    Task DeleteQueuedEventAsync(long id, CancellationToken cancellationToken);
    Task RescheduleQueuedEventAsync(long id, int retryCount, DateTimeOffset nextRetryAt, CancellationToken cancellationToken);
    Task SavePolicyCacheAsync(CachedPolicyRecord policyRecord, CancellationToken cancellationToken);
    Task<CachedPolicyRecord?> GetPolicyCacheAsync(CancellationToken cancellationToken);
}
