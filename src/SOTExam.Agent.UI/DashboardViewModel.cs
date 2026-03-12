namespace SOTExam.Agent.UI;

internal static class DashboardViewModelFactory
{
    public static DashboardViewModel Create(string status, string? activeSessionId)
    {
        var checkedAt = DateTime.Now;
        return new DashboardViewModel(
            StatusPresentation.Resolve(status),
            $"{UiCopy.Dashboard.LastCheckedPrefix} {checkedAt:dd MMM yyyy HH:mm:ss}",
            Environment.MachineName,
            string.IsNullOrWhiteSpace(activeSessionId) ? UiCopy.Dashboard.IdleSession : activeSessionId,
            checkedAt.ToString("dd MMM yyyy HH:mm:ss"),
            UiCopy.App.BridgeUrl,
            Application.ProductVersion,
            UiCopy.App.LogsPath);
    }
}

internal sealed record DashboardViewModel(
    ResolvedStatus Status,
    string LastCheckedText,
    string DeviceName,
    string SessionText,
    string UpdatedText,
    string BridgeUrl,
    string VersionText,
    string LogsPath);
