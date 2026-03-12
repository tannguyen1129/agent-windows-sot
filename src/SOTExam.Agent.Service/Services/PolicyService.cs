using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public sealed class PolicyService
{
    public IReadOnlyList<string> EvaluateViolations(PostureSnapshot posture, PolicySettings policy)
    {
        var violations = new List<string>();

        if (policy.RequireSingleMonitor && posture.MonitorCount > 1)
        {
            violations.Add("MULTI_MONITOR_NOT_ALLOWED");
        }

        if (policy.RequireNonAdminUser && posture.IsUserAdmin)
        {
            violations.Add("ADMIN_USER_NOT_ALLOWED");
        }

        if (policy.RequireNoVm && posture.VmSuspected)
        {
            violations.Add("VM_ENVIRONMENT_NOT_ALLOWED");
        }

        if (posture.BlockedProcesses.Count > 0)
        {
            violations.Add("BLOCKED_PROCESS_RUNNING");
        }

        if (policy.EnforceAllowedProcesses && policy.AllowedProcesses.Count > 0)
        {
            var allowed = policy.AllowedProcesses
                .Concat(policy.AllowedProcessExclusions)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var unknown = posture.RunningProcesses
                .Where(name => !allowed.Contains(name))
                .ToArray();
            if (unknown.Length > 0)
            {
                violations.Add("NON_ALLOWLIST_PROCESS_RUNNING");
            }
        }

        return violations;
    }
}
