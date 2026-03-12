namespace SOTExam.Agent.Service.Models;

public sealed record PostureSnapshot(
    int MonitorCount,
    bool IsUserAdmin,
    bool VmSuspected,
    IReadOnlyList<string> BlockedProcesses,
    IReadOnlyList<string> RunningProcesses,
    IReadOnlyList<string> Violations,
    DateTimeOffset CollectedAtUtc);
