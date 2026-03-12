namespace SOTExam.Agent.Service.Models;

public sealed record RuntimeStateResponse(
    bool Active,
    string? ExamSessionId,
    string PolicyVersion,
    bool DisableHotkeys,
    bool DisableClipboard,
    bool EnforceAllowedProcesses,
    DateTimeOffset ServerTimeUtc);
