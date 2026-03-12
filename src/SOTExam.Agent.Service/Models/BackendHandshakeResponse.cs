namespace SOTExam.Agent.Service.Models;

public sealed record BackendHandshakeResponse(
    string ExamSessionId,
    string InfraType,
    string ConnectionToken,
    string WsPath,
    string MonitoringToken,
    string MonitoringSessionId,
    string Ip,
    string VmUsername,
    int Port);
