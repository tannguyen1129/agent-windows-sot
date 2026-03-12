namespace SOTExam.Agent.Service.Models;

public sealed record LocalHandshakeRequest(
    string JoinIntentToken,
    string DeviceId,
    string BackendBaseUrl);
