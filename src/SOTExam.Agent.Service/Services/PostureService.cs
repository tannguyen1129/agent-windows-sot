using System.Diagnostics;
using System.Management;
using System.Security.Principal;
using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public sealed class PostureService
{
    private readonly ILogger<PostureService> _logger;

    public PostureService(ILogger<PostureService> logger)
    {
        _logger = logger;
    }

    public PostureSnapshot Collect(AgentOptions options)
    {
        var effectiveBlocked = options.BlockedProcesses
            .Concat(options.Policy.BlockedProcesses)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var blockedHits = FindBlockedProcesses(effectiveBlocked);
        var running = GetRunningProcessNames();
        return new PostureSnapshot(
            MonitorCount: DetectMonitorCount(),
            IsUserAdmin: IsCurrentUserAdmin(),
            VmSuspected: IsVmSuspected(),
            BlockedProcesses: blockedHits,
            RunningProcesses: running,
            Violations: [],
            CollectedAtUtc: DateTimeOffset.UtcNow);
    }

    private static bool IsCurrentUserAdmin()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    private int DetectMonitorCount()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DesktopMonitor");
            return Math.Max(1, searcher.Get().Count);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to query monitor count. Returning fallback 1.");
            return 1;
        }
    }

    private bool IsVmSuspected()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT Manufacturer, Model FROM Win32_ComputerSystem");
            foreach (var item in searcher.Get())
            {
                var manufacturer = (item["Manufacturer"]?.ToString() ?? string.Empty).ToLowerInvariant();
                var model = (item["Model"]?.ToString() ?? string.Empty).ToLowerInvariant();
                var fingerprint = $"{manufacturer} {model}";
                if (fingerprint.Contains("vmware") ||
                    fingerprint.Contains("virtualbox") ||
                    fingerprint.Contains("kvm") ||
                    fingerprint.Contains("hyper-v"))
                {
                    return true;
                }
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to evaluate VM detection. Returning false.");
            return false;
        }
    }

    private static IReadOnlyList<string> FindBlockedProcesses(IReadOnlyCollection<string> blockedProcessNames)
    {
        if (blockedProcessNames.Count == 0)
        {
            return [];
        }

        var running = Process.GetProcesses()
            .Select(p => p.ProcessName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return blockedProcessNames
            .Where(name => running.Contains(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static IReadOnlyList<string> GetRunningProcessNames()
    {
        return Process.GetProcesses()
            .Select(p => p.ProcessName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
