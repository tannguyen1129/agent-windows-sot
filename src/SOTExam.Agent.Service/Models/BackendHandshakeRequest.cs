namespace SOTExam.Agent.Service.Models;

public sealed record BackendHandshakeRequest(
    string JoinIntentToken,
    string DeviceId,
    string Nonce,
    string Signature,
    long TimestampUnix,
    PostureSnapshot Posture);
