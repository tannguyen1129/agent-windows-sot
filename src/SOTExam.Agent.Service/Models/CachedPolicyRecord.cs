namespace SOTExam.Agent.Service.Models;

public sealed record CachedPolicyRecord(
    string PolicyVersion,
    string PolicyJson,
    DateTimeOffset FetchedAtUtc);
