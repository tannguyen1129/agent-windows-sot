using Microsoft.Extensions.Options;
using Serilog;
using SOTExam.Agent.Service.Models;
using SOTExam.Agent.Service.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWindowsService();
builder.WebHost.UseUrls("http://127.0.0.1:17777");

builder.Services.Configure<AgentOptions>(builder.Configuration.GetSection(AgentOptions.SectionName));

var bootstrapOptions = builder.Configuration
    .GetSection(AgentOptions.SectionName)
    .Get<AgentOptions>() ?? new AgentOptions();
var logDir = Path.GetDirectoryName(bootstrapOptions.LogFilePath);
if (!string.IsNullOrWhiteSpace(logDir))
{
    Directory.CreateDirectory(logDir);
}

builder.Host.UseSerilog((_, _, config) =>
{
    config
        .Enrich.FromLogContext()
        .WriteTo.File(
            path: bootstrapOptions.LogFilePath,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14,
            shared: true);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalBridgeCors", policy =>
    {
        if (bootstrapOptions.AllowedFrontendOrigins.Count == 0)
        {
            policy.WithOrigins("http://localhost:3000");
        }
        else
        {
            policy.WithOrigins(bootstrapOptions.AllowedFrontendOrigins.ToArray());
        }
        policy.AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddSingleton<IDpapiSecretStore, DpapiSecretStore>();
builder.Services.AddSingleton<NonceService>();
builder.Services.AddSingleton<SignatureService>();
builder.Services.AddSingleton<PostureService>();
builder.Services.AddSingleton<PolicyService>();
builder.Services.AddSingleton<ActiveSessionState>();
builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<IOptions<AgentOptions>>().Value;
    return new RuntimePolicyState(options.Policy);
});
builder.Services.AddSingleton<ILocalStore, SqliteLocalStore>();
builder.Services.AddHttpClient<IBackendGatewayClient, BackendGatewayClient>();
builder.Services.AddSingleton<PolicySyncService>();
builder.Services.AddHostedService<BootstrapWorker>();
builder.Services.AddHostedService<TamperGuardWorker>();
builder.Services.AddHostedService<HeartbeatWorker>();
builder.Services.AddHostedService<RuntimePolicyWorker>();
builder.Services.AddHostedService<PolicySyncWorker>();

var app = builder.Build();
app.UseCors("LocalBridgeCors");

app.MapGet("/health", (ActiveSessionState sessionState) =>
{
    return Results.Ok(new
    {
        ok = true,
        service = "SOTExam.Agent.Service",
        activeSessionId = sessionState.Current?.ExamSessionId
    });
});

app.MapGet("/api/v1/runtime-state", (RuntimePolicyState runtimePolicyState, ActiveSessionState sessionState) =>
{
    var snapshot = runtimePolicyState.GetSnapshot();
    var session = sessionState.Current;
    return Results.Ok(new RuntimeStateResponse(
        Active: session is not null,
        ExamSessionId: session?.ExamSessionId,
        PolicyVersion: snapshot.Version,
        DisableHotkeys: snapshot.Policy.DisableHotkeys,
        DisableClipboard: snapshot.Policy.DisableClipboard,
        EnforceAllowedProcesses: snapshot.Policy.EnforceAllowedProcesses,
        ServerTimeUtc: DateTimeOffset.UtcNow));
});

app.MapPost("/api/v1/handshake", async (
    LocalHandshakeRequest request,
    IOptions<AgentOptions> optionsAccessor,
    IDpapiSecretStore secretStore,
    NonceService nonceService,
    SignatureService signatureService,
    PostureService postureService,
    PolicyService policyService,
    RuntimePolicyState runtimePolicyState,
    IBackendGatewayClient backendGatewayClient,
    ActiveSessionState activeSessionState,
    ILocalStore localStore,
    ILoggerFactory loggerFactory,
    CancellationToken cancellationToken) =>
{
    var options = optionsAccessor.Value;
    var logger = loggerFactory.CreateLogger("HandshakeEndpoint");

    if (string.IsNullOrWhiteSpace(request.JoinIntentToken) ||
        string.IsNullOrWhiteSpace(request.DeviceId) ||
        string.IsNullOrWhiteSpace(request.BackendBaseUrl))
    {
        return Results.BadRequest(new { error = "joinIntentToken, deviceId, backendBaseUrl are required." });
    }

    if (!Uri.TryCreate(request.BackendBaseUrl, UriKind.Absolute, out var backendUri) ||
        !string.Equals(backendUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest(new { error = "backendBaseUrl must be a valid HTTPS URL." });
    }

    if (!options.IsBackendAllowed(request.BackendBaseUrl))
    {
        logger.LogWarning("Rejected handshake due to backend whitelist mismatch: {BackendBaseUrl}", request.BackendBaseUrl);
        return Results.BadRequest(new { error = "backendBaseUrl is not allowed." });
    }

    var sharedSecret = await secretStore.GetOrInitializeSecretAsync(options, cancellationToken);
    if (string.IsNullOrWhiteSpace(sharedSecret))
    {
        return Results.Problem("Agent secret is not provisioned.");
    }

    var rawPosture = postureService.Collect(options);
    var runtimePolicy = runtimePolicyState.GetSnapshot().Policy;
    var violations = policyService.EvaluateViolations(rawPosture, runtimePolicy);
    var posture = rawPosture with { Violations = violations };
    if (violations.Count > 0 && string.Equals(runtimePolicy.ViolationAction, "terminate", StringComparison.OrdinalIgnoreCase))
    {
        logger.LogWarning("Handshake denied by policy violation: {Violations}", string.Join(",", violations));
        return Results.BadRequest(new { error = "policy_violation", violations });
    }

    var nonce = nonceService.GenerateNonce();
    var timestampUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    var signature = signatureService.SignHandshake(
        sharedSecret,
        request.JoinIntentToken,
        request.DeviceId,
        nonce,
        timestampUnix);

    var backendRequest = new BackendHandshakeRequest(
        request.JoinIntentToken,
        request.DeviceId,
        nonce,
        signature,
        timestampUnix,
        posture);

    var backendResponse = await backendGatewayClient.SendHandshakeAsync(
        request.BackendBaseUrl,
        options.AgentKey,
        backendRequest,
        cancellationToken);

    if (backendResponse is null)
    {
        return Results.Problem("Gateway handshake failed. See service logs.");
    }

    var session = new ActiveSession(
        backendResponse.ExamSessionId,
        request.DeviceId,
        request.BackendBaseUrl);
    activeSessionState.Update(session);
    await localStore.UpsertActiveSessionAsync(session, cancellationToken);

    if (violations.Count > 0)
    {
        var payload = JsonSerializer.Serialize(new
        {
            session.ExamSessionId,
            request.DeviceId,
            violations,
            at = DateTimeOffset.UtcNow
        });
        await localStore.EnqueueEventAsync("violation", payload, DateTimeOffset.UtcNow, cancellationToken);
    }

    var response = new LocalHandshakeResponse(
        request.JoinIntentToken,
        request.DeviceId,
        nonce,
        signature,
        timestampUnix,
        posture,
        options.AgentKey,
        backendResponse);

    return Results.Ok(response);
});

app.MapPost("/api/v1/finish", async (
    LocalFinishRequest request,
    IOptions<AgentOptions> optionsAccessor,
    ActiveSessionState activeSessionState,
    ILocalStore localStore,
    IBackendGatewayClient backendGatewayClient,
    CancellationToken cancellationToken) =>
{
    var options = optionsAccessor.Value;
    if (string.IsNullOrWhiteSpace(request.ExamId))
    {
        return Results.BadRequest(new { error = "examId is required." });
    }

    var current = activeSessionState.Current;
    if (current is not null)
    {
        await localStore.MarkSessionFinishedAsync(current.ExamSessionId, cancellationToken);
        activeSessionState.Clear();
    }

    if (current is null)
    {
        return Results.Ok(new { ok = true, note = "No active session to close." });
    }

    var sent = await backendGatewayClient.SendFinishAsync(
        current.BackendBaseUrl,
        request.ExamId,
        options.AgentKey,
        new
        {
            examSessionId = request.ExamSessionId ?? current.ExamSessionId,
            reason = request.Reason ?? "finish"
        },
        cancellationToken);

    return Results.Ok(new { ok = true, backendNotified = sent });
});

app.Run();
