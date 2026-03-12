using SOTExam.Agent.Service.Models;
using SOTExam.Agent.Service.Services;
using Xunit;

namespace SOTExam.Agent.Service.Tests;

public sealed class PolicyServiceTests
{
    [Fact]
    public void EvaluateViolations_ReturnsExpectedCoreViolations()
    {
        var policy = new PolicySettings
        {
            RequireSingleMonitor = true,
            RequireNonAdminUser = true,
            RequireNoVm = true
        };
        var posture = new PostureSnapshot(
            MonitorCount: 2,
            IsUserAdmin: true,
            VmSuspected: true,
            BlockedProcesses: ["AnyDesk"],
            RunningProcesses: ["AnyDesk", "chrome"],
            Violations: [],
            CollectedAtUtc: DateTimeOffset.UtcNow);

        var violations = new PolicyService().EvaluateViolations(posture, policy);

        Assert.Contains("MULTI_MONITOR_NOT_ALLOWED", violations);
        Assert.Contains("ADMIN_USER_NOT_ALLOWED", violations);
        Assert.Contains("VM_ENVIRONMENT_NOT_ALLOWED", violations);
        Assert.Contains("BLOCKED_PROCESS_RUNNING", violations);
    }

    [Fact]
    public void EvaluateViolations_ReturnsAllowlistViolationWhenUnknownProcessDetected()
    {
        var policy = new PolicySettings
        {
            EnforceAllowedProcesses = true,
            AllowedProcesses = ["explorer", "SOTExam.Agent.UI"],
            AllowedProcessExclusions = ["dwm"]
        };
        var posture = new PostureSnapshot(
            MonitorCount: 1,
            IsUserAdmin: false,
            VmSuspected: false,
            BlockedProcesses: [],
            RunningProcesses: ["explorer", "notepad"],
            Violations: [],
            CollectedAtUtc: DateTimeOffset.UtcNow);

        var violations = new PolicyService().EvaluateViolations(posture, policy);

        Assert.Contains("NON_ALLOWLIST_PROCESS_RUNNING", violations);
    }
}
