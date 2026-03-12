using Microsoft.Extensions.Options;
using SOTExam.Agent.Service.Models;
using System.Diagnostics;
using System.Text.Json;

namespace SOTExam.Agent.Service.Services;

public sealed class RuntimePolicyWorker : BackgroundService
{
    private readonly AgentOptions _options;
    private readonly ActiveSessionState _activeSessionState;
    private readonly RuntimePolicyState _runtimePolicyState;
    private readonly PostureService _postureService;
    private readonly PolicyService _policyService;
    private readonly IBackendGatewayClient _backendGatewayClient;
    private readonly ILocalStore _localStore;
    private readonly ILogger<RuntimePolicyWorker> _logger;
    private DateTimeOffset _lastHotkeyLogAt = DateTimeOffset.MinValue;

    public RuntimePolicyWorker(
        IOptions<AgentOptions> options,
        ActiveSessionState activeSessionState,
        RuntimePolicyState runtimePolicyState,
        PostureService postureService,
        PolicyService policyService,
        IBackendGatewayClient backendGatewayClient,
        ILocalStore localStore,
        ILogger<RuntimePolicyWorker> logger)
    {
        _options = options.Value;
        _activeSessionState = activeSessionState;
        _runtimePolicyState = runtimePolicyState;
        _postureService = postureService;
        _policyService = policyService;
        _backendGatewayClient = backendGatewayClient;
        _localStore = localStore;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(3));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var session = _activeSessionState.Current;
            if (session is null)
            {
                continue;
            }

            var activePolicy = _runtimePolicyState.GetSnapshot().Policy;

            if (activePolicy.DisableClipboard)
            {
                ClearClipboardBestEffort();
            }

            if (activePolicy.DisableHotkeys &&
                DateTimeOffset.UtcNow - _lastHotkeyLogAt > TimeSpan.FromMinutes(5))
            {
                _lastHotkeyLogAt = DateTimeOffset.UtcNow;
                _logger.LogWarning("DisableHotkeys is enabled but full OS-level hotkey interception is not implemented yet.");
            }

            var rawPosture = _postureService.Collect(_options);
            var violations = _policyService.EvaluateViolations(rawPosture, activePolicy);
            if (violations.Count == 0)
            {
                continue;
            }

            var posture = rawPosture with { Violations = violations };
            if (activePolicy.KillBlockedProcesses && posture.BlockedProcesses.Count > 0)
            {
                KillBlockedProcesses(posture.BlockedProcesses);
            }

            if (activePolicy.EnforceAllowedProcesses && activePolicy.AllowedProcesses.Count > 0)
            {
                if (activePolicy.KillNonAllowlistedProcesses)
                {
                    KillNonAllowlistedProcesses(activePolicy);
                }
                else
                {
                    _logger.LogWarning("Allowlist violation detected but KillNonAllowlistedProcesses=false (monitor-only mode).");
                }
            }

            _logger.LogWarning(
                "Policy violation detected during active session {ExamSessionId}: {Violations}",
                session.ExamSessionId,
                string.Join(",", violations));

            var payload = JsonSerializer.Serialize(new
            {
                session.ExamSessionId,
                session.DeviceId,
                violations,
                at = DateTimeOffset.UtcNow
            });
            await _localStore.EnqueueEventAsync("violation", payload, DateTimeOffset.UtcNow, stoppingToken);

            var heartbeat = new BackendHeartbeatRequest(session.ExamSessionId, session.DeviceId, posture);
            _ = await _backendGatewayClient.SendHeartbeatAsync(
                session.BackendBaseUrl,
                _options.AgentKey,
                heartbeat,
                stoppingToken);

            if (string.Equals(activePolicy.ViolationAction, "terminate", StringComparison.OrdinalIgnoreCase))
            {
                await _localStore.MarkSessionFinishedAsync(session.ExamSessionId, stoppingToken);
                _activeSessionState.Clear();
                _logger.LogWarning("Session terminated locally due to violationAction=terminate");
            }
        }
    }

    private void ClearClipboardBestEffort()
    {
        try
        {
            var process = Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c echo.|clip",
                CreateNoWindow = true,
                UseShellExecute = false
            });
            process?.WaitForExit(1000);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to clear clipboard.");
        }
    }

    private void KillBlockedProcesses(IReadOnlyList<string> blockedProcessNames)
    {
        foreach (var processName in blockedProcessNames)
        {
            try
            {
                foreach (var process in Process.GetProcessesByName(processName))
                {
                    process.Kill(entireProcessTree: true);
                    _logger.LogWarning("Killed blocked process: {ProcessName} ({Pid})", processName, process.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Failed to kill blocked process {ProcessName}", processName);
            }
        }
    }

    private void KillNonAllowlistedProcesses(PolicySettings policy)
    {
        var critical = new[]
        {
            "System",
            "Idle",
            "Registry",
            "smss",
            "csrss",
            "wininit",
            "services",
            "lsass",
            "svchost",
            "winlogon",
            "fontdrvhost",
            "dwm",
            "sihost",
            "taskhostw",
            "startmenuexperiencehost",
            "shellexperiencehost",
            "explorer",
            "ctfmon",
            "SearchIndexer",
            "SearchHost",
            "RuntimeBroker",
            "conhost",
            "WmiPrvSE",
            "MsMpEng",
            "SecurityHealthService",
            "audiodg",
            "spoolsv",
            "SOTExam.Agent.Service",
            "SOTExam.Agent.UI"
        };

        var allow = policy.AllowedProcesses
            .Concat(policy.AllowedProcessExclusions)
            .Concat(critical)
            .Concat(policy.CriticalProcesses)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var process in Process.GetProcesses())
        {
            try
            {
                if (process.SessionId == 0)
                {
                    continue;
                }

                var name = process.ProcessName;
                if (allow.Contains(name))
                {
                    continue;
                }

                if (process.MainWindowHandle == IntPtr.Zero)
                {
                    continue;
                }

                process.Kill(entireProcessTree: true);
                _logger.LogWarning("Killed non-allowlisted process: {ProcessName} ({Pid})", name, process.Id);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Failed to enforce allowlist for process.");
            }
        }
    }
}
