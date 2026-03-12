namespace SOTExam.Agent.Service.Models;

public sealed record BackendHeartbeatRequest(
    string ExamSessionId,
    string DeviceId,
    PostureSnapshot Posture);
