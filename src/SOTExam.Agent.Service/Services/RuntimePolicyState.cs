using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public sealed class RuntimePolicyState
{
    private readonly object _sync = new();
    private PolicySettings _policy;
    private string _policyVersion = "local";
    private DateTimeOffset _updatedAtUtc = DateTimeOffset.UtcNow;

    public RuntimePolicyState(PolicySettings initialPolicy)
    {
        _policy = Clone(initialPolicy);
    }

    public PolicySnapshot GetSnapshot()
    {
        lock (_sync)
        {
            return new PolicySnapshot(Clone(_policy), _policyVersion, _updatedAtUtc);
        }
    }

    public void Update(PolicySettings policy, string version)
    {
        lock (_sync)
        {
            _policy = Clone(policy);
            _policyVersion = string.IsNullOrWhiteSpace(version) ? "unknown" : version;
            _updatedAtUtc = DateTimeOffset.UtcNow;
        }
    }

    private static PolicySettings Clone(PolicySettings source)
    {
        return new PolicySettings
        {
            RequireSingleMonitor = source.RequireSingleMonitor,
            RequireNonAdminUser = source.RequireNonAdminUser,
            RequireNoVm = source.RequireNoVm,
            BlockedProcesses = [.. source.BlockedProcesses],
            AllowedProcesses = [.. source.AllowedProcesses],
            EnforceAllowedProcesses = source.EnforceAllowedProcesses,
            KillNonAllowlistedProcesses = source.KillNonAllowlistedProcesses,
            AllowedProcessExclusions = [.. source.AllowedProcessExclusions],
            CriticalProcesses = [.. source.CriticalProcesses],
            DisableClipboard = source.DisableClipboard,
            DisableHotkeys = source.DisableHotkeys,
            KillBlockedProcesses = source.KillBlockedProcesses,
            HeartbeatIntervalSec = source.HeartbeatIntervalSec,
            ViolationAction = source.ViolationAction
        };
    }
}

public sealed record PolicySnapshot(PolicySettings Policy, string Version, DateTimeOffset UpdatedAtUtc);
