using System.IO;

namespace SOTExam.Agent.UI;

internal static class UiComponents
{
    public static Icon LoadFormIcon()
    {
        var iconPath = Path.Combine(AppContext.BaseDirectory, "SOTGuard.ico");
        return File.Exists(iconPath) ? new Icon(iconPath) : Theme.Icons.FallbackFormIcon;
    }
}
