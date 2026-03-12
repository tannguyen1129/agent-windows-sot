var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { ok = true, service = "MockGateway" }));

app.MapPost("/api/agent/handshake", async (HttpRequest request) =>
{
    var body = await request.ReadFromJsonAsync<Dictionary<string, object?>>() ?? new();
    var joinIntentToken = body.TryGetValue("joinIntentToken", out var token) ? token?.ToString() ?? string.Empty : string.Empty;
    var deviceId = body.TryGetValue("deviceId", out var d) ? d?.ToString() ?? string.Empty : string.Empty;
    if (string.IsNullOrWhiteSpace(joinIntentToken) || string.IsNullOrWhiteSpace(deviceId))
    {
        return Results.BadRequest(new { error = "joinIntentToken and deviceId are required." });
    }

    return Results.Ok(new
    {
        examSessionId = "exam-session-local-001",
        infraType = "VDI",
        connectionToken = "conn-token-local",
        wsPath = "/ws/monitoring",
        monitoringToken = "monitor-token-local",
        monitoringSessionId = "monitor-session-local-001",
        ip = "10.10.10.10",
        vmUsername = "candidate01",
        port = 3389
    });
});

app.MapPost("/api/agent/heartbeat", () =>
{
    return Results.Ok(new
    {
        ok = true,
        serverTime = DateTimeOffset.UtcNow
    });
});

app.MapGet("/api/agent/policy", () =>
{
    return Results.Ok(new
    {
        policyVersion = "mock-v1",
        policy = new
        {
            requireSingleMonitor = true,
            requireNonAdminUser = false,
            requireNoVm = false,
            blockedProcesses = new[] { "AnyDesk", "TeamViewer", "obs64" },
            allowedProcesses = Array.Empty<string>(),
            enforceAllowedProcesses = false,
            killNonAllowlistedProcesses = false,
            allowedProcessExclusions = new[] { "explorer", "dwm", "taskhostw" },
            criticalProcesses = new[] { "svchost", "lsass", "winlogon" },
            disableClipboard = false,
            disableHotkeys = true,
            killBlockedProcesses = false,
            heartbeatIntervalSec = 15,
            violationAction = "warn"
        }
    });
});

app.MapPost("/api/exams/{id}/finish", (string id) =>
{
    return Results.Ok(new { ok = true, examId = id, closedAt = DateTimeOffset.UtcNow });
});

app.Run();
