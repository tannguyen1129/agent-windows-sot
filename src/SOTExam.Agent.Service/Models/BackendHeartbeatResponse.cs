namespace SOTExam.Agent.Service.Models;

public sealed record BackendHeartbeatResponse(
    bool Ok,
    DateTimeOffset ServerTime);
