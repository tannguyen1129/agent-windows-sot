using System.Drawing.Drawing2D;

namespace SOTExam.Agent.UI;

internal enum ButtonStyle
{
    Primary,
    Secondary,
    Subtle,
    DangerSubtle
}

internal static class UiChrome
{
    public static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
    {
        var diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void ApplyRoundedRegion(Control control, int radius)
    {
        void Apply()
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            using var path = CreateRoundedPath(new Rectangle(0, 0, control.Width - 1, control.Height - 1), radius);
            control.Region?.Dispose();
            control.Region = new Region(path);
        }

        control.Resize += (_, _) => Apply();
        Apply();
    }
}

internal sealed class SurfacePanel : Panel
{
    private Size _appliedRegionSize;

    public int Radius { get; set; } = Theme.Radius.Xl;
    public Color BorderColor { get; set; } = Theme.Colors.Border;
    public Color FillColor { get; set; } = Theme.Colors.Surface;
    public Color FillColor2 { get; set; } = Theme.Colors.Surface;
    public bool UseGradient { get; set; }

    public SurfacePanel()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            return;
        }

        using var path = UiChrome.CreateRoundedPath(rect, Radius);
        using Brush fill = UseGradient
            ? new LinearGradientBrush(rect, FillColor, FillColor2, LinearGradientMode.ForwardDiagonal)
            : new SolidBrush(FillColor);
        using var border = new Pen(BorderColor);

        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);

        if (_appliedRegionSize != Size)
        {
            Region?.Dispose();
            Region = new Region(path);
            _appliedRegionSize = Size;
        }
    }
}

internal sealed class ModernButton : Button
{
    private readonly ButtonStyle _style;
    private bool _hovered;
    private bool _pressed;

    public ModernButton(ButtonStyle style)
    {
        _style = style;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        TabStop = true;
        DoubleBuffered = true;
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        _pressed = true;
        Invalidate();
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);

        var palette = ResolvePalette();
        using var path = UiChrome.CreateRoundedPath(rect, Theme.Radius.Md);
        using var fill = new SolidBrush(palette.Fill);
        using var border = new Pen(palette.Border);

        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);

        if (Focused)
        {
            var focusRect = Rectangle.Inflate(rect, -4, -4);
            using var focusPath = UiChrome.CreateRoundedPath(focusRect, Theme.Radius.Sm);
            using var focusPen = new Pen(Theme.Colors.Focus);
            e.Graphics.DrawPath(focusPen, focusPath);
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            rect,
            palette.Text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private (Color Fill, Color Border, Color Text) ResolvePalette()
    {
        return _style switch
        {
            ButtonStyle.Primary => _pressed
                ? (Theme.Colors.PrimaryPressed, Theme.Colors.PrimaryPressed, Theme.Colors.Surface)
                : _hovered
                    ? (Theme.Colors.PrimaryHover, Theme.Colors.PrimaryHover, Theme.Colors.Surface)
                    : (Theme.Colors.Primary, Theme.Colors.Primary, Theme.Colors.Surface),
            ButtonStyle.Secondary => _pressed
                ? (Theme.Colors.SecondaryPressedFill, Theme.Colors.SecondaryPressedBorder, Theme.Colors.TextPrimary)
                : _hovered
                    ? (Theme.Colors.SurfaceSubtle, Theme.Colors.SecondaryPressedBorder, Theme.Colors.TextPrimary)
                    : (Theme.Colors.Surface, Theme.Colors.BorderStrong, Theme.Colors.TextPrimary),
            ButtonStyle.DangerSubtle => _pressed
                ? (Color.FromArgb(254, 242, 242), Theme.Colors.DangerPressedBorder, Color.FromArgb(153, 27, 27))
                : _hovered
                    ? (Color.FromArgb(254, 242, 242), Theme.Colors.DangerHoverBorder, Color.FromArgb(153, 27, 27))
                    : (Theme.Colors.Surface, Theme.Colors.DangerBorder, Theme.Colors.DangerText),
            _ => _pressed
                ? (Theme.Colors.SecondaryPressedFill, Theme.Colors.Border, Theme.Colors.TextSecondary)
                : _hovered
                    ? (Theme.Colors.SurfaceSubtle, Theme.Colors.Border, Theme.Colors.TextPrimary)
                    : (Theme.Colors.SubtleFill, Theme.Colors.Border, Theme.Colors.TextSecondary)
        };
    }
}
