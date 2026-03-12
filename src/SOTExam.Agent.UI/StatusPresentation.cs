namespace SOTExam.Agent.UI;

internal static class StatusPresentation
{
    public static ResolvedStatus Resolve(string status)
    {
        var tone = ResolveTone(status);
        var copy = UiCopy.Dashboard.ResolveState(tone, status);
        var palette = tone switch
        {
            StatusTone.Online => new StatusPalette(Theme.Colors.SuccessFill, Theme.Colors.SuccessText),
            StatusTone.Offline => new StatusPalette(Theme.Colors.DangerFill, Theme.Colors.DangerText),
            _ => new StatusPalette(Theme.Colors.WarningFill, Theme.Colors.WarningText)
        };

        return new ResolvedStatus(tone, palette, copy);
    }

    private static StatusTone ResolveTone(string status)
    {
        if (status.Contains("online", StringComparison.OrdinalIgnoreCase) ||
            status.Contains("success", StringComparison.OrdinalIgnoreCase))
        {
            return StatusTone.Online;
        }

        if (status.Contains("offline", StringComparison.OrdinalIgnoreCase))
        {
            return StatusTone.Offline;
        }

        return StatusTone.Warning;
    }
}

internal enum StatusTone
{
    Online,
    Offline,
    Warning
}

internal sealed record StatusPalette(Color BadgeBackColor, Color BadgeForeColor);

internal sealed record DashboardStateCopy(
    string BadgeText,
    string Title,
    string Description,
    string Impact,
    string ActionIntro,
    string SupportNote,
    string[] Steps);

internal sealed record ResolvedStatus(
    StatusTone Tone,
    StatusPalette Palette,
    DashboardStateCopy Copy);
