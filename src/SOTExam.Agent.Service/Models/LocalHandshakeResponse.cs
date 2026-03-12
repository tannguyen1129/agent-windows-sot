namespace SOTExam.Agent.Service.Models;

public sealed record LocalHandshakeResponse(
    string JoinIntentToken,
    string DeviceId,
    string Nonce,
    string Signature,
    long TimestampUnix,
    PostureSnapshot Posture,
    string AgentKey,
    BackendHandshakeResponse BackendSession);
