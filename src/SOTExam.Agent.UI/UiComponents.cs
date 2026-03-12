using System.Diagnostics;

namespace SOTExam.Agent.UI;

internal static class UiComponents
{
    public static Icon LoadFormIcon()
    {
        var iconPath = Path.Combine(AppContext.BaseDirectory, "SOTGuard.ico");
        return File.Exists(iconPath) ? new Icon(iconPath) : Theme.Icons.FallbackFormIcon;
    }

    public static Label CreateStatusBadge()
    {
        var label = new Label
        {
            AutoSize = false,
            Size = Theme.Sizes.StatusBadge,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Theme.Typography.BodyStrong(9.5F)
        };
        UiChrome.ApplyRoundedRegion(label, Theme.Radius.Md);
        return label;
    }

    public static Label CreateValueLabel()
    {
        return new Label
        {
            Dock = DockStyle.Fill,
            Font = Theme.Typography.BodyStrong(11F),
            ForeColor = Theme.Colors.TextPrimary,
            BackColor = Theme.Colors.SurfaceSubtle,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
    }

    public static LinkLabel CreateBridgeLink()
    {
        var link = new LinkLabel
        {
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Mono(),
            BackColor = Theme.Colors.SurfaceSubtle,
            LinkColor = Theme.Colors.PrimaryLink,
            ActiveLinkColor = Theme.Colors.PrimaryLinkActive,
            VisitedLinkColor = Theme.Colors.PrimaryLink,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        link.LinkClicked += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(link.Text))
            {
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = link.Text,
                UseShellExecute = true
            });
        };
        return link;
    }

    public static ModernButton CreateDashboardButton(string text, ButtonStyle style, EventHandler onClick)
    {
        var button = new ModernButton(style)
        {
            Text = text,
            Dock = DockStyle.Fill,
            Height = Theme.Sizes.ButtonHeight,
            Margin = new Padding(Theme.Spacing.Xs, 0, Theme.Spacing.Xs, 0),
            Font = Theme.Typography.BodyStrong()
        };
        button.Click += onClick;
        return button;
    }
}
