namespace SOTExam.Agent.Service.Models;

public sealed record LocalFinishRequest(
    string ExamId,
    string? ExamSessionId,
    string? Reason);
