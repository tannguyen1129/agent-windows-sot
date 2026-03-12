namespace SOTExam.Agent.Service.Models;

public sealed record QueuedEventItem(
    long Id,
    string EventType,
    string PayloadJson,
    int RetryCount,
    DateTimeOffset NextRetryAt);
