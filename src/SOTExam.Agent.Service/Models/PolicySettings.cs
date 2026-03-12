namespace SOTExam.Agent.Service.Models;

public sealed class PolicySettings
{
    public bool RequireSingleMonitor { get; set; } = true;
    public bool RequireNonAdminUser { get; set; } = false;
    public bool RequireNoVm { get; set; } = false;
    public List<string> BlockedProcesses { get; set; } = [];
    public List<string> AllowedProcesses { get; set; } = [];
    public bool EnforceAllowedProcesses { get; set; } = false;
    public bool KillNonAllowlistedProcesses { get; set; } = false;
    public List<string> AllowedProcessExclusions { get; set; } = [];
    public List<string> CriticalProcesses { get; set; } = [];
    public bool DisableClipboard { get; set; } = false;
    public bool DisableHotkeys { get; set; } = false;
    public bool KillBlockedProcesses { get; set; } = false;
    public int HeartbeatIntervalSec { get; set; } = 15;
    public string ViolationAction { get; set; } = "warn";
}
