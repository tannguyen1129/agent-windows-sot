namespace SOTExam.Agent.UI;

internal static class Theme
{
    internal static class Colors
    {
        public static readonly Color AppBackground = Color.FromArgb(244, 247, 251);
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceSubtle = Color.FromArgb(248, 250, 252);
        public static readonly Color SurfaceMuted = Color.FromArgb(246, 249, 252);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color BorderStrong = Color.FromArgb(203, 213, 225);
        public static readonly Color BorderHero = Color.FromArgb(25, 58, 110);
        public static readonly Color BorderBrand = Color.FromArgb(215, 223, 234);

        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color TextOnDark = Color.White;
        public static readonly Color TextOnDarkSecondary = Color.FromArgb(222, 232, 245);
        public static readonly Color TextOnDarkMuted = Color.FromArgb(173, 189, 211);

        public static readonly Color HeroStart = Color.FromArgb(12, 28, 61);
        public static readonly Color HeroEnd = Color.FromArgb(20, 45, 92);
        public static readonly Color BrandFill = Color.FromArgb(222, 235, 255);
        public static readonly Color BrandText = Color.FromArgb(10, 24, 56);

        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);
        public static readonly Color PrimaryPressed = Color.FromArgb(22, 78, 177);
        public static readonly Color PrimaryLink = Color.FromArgb(29, 78, 216);
        public static readonly Color PrimaryLinkActive = Color.FromArgb(30, 64, 175);
        public static readonly Color Focus = Color.FromArgb(120, 59, 130, 246);

        public static readonly Color SuccessFill = Color.FromArgb(220, 252, 231);
        public static readonly Color SuccessText = Color.FromArgb(22, 101, 52);
        public static readonly Color DangerFill = Color.FromArgb(254, 226, 226);
        public static readonly Color DangerText = Color.FromArgb(185, 28, 28);
        public static readonly Color DangerBorder = Color.FromArgb(254, 202, 202);
        public static readonly Color DangerHoverBorder = Color.FromArgb(248, 113, 113);
        public static readonly Color DangerPressedBorder = Color.FromArgb(252, 165, 165);
        public static readonly Color WarningFill = Color.FromArgb(255, 247, 214);
        public static readonly Color WarningText = Color.FromArgb(180, 83, 9);

        public static readonly Color InfoFill = Color.FromArgb(219, 234, 254);
        public static readonly Color InfoText = Color.FromArgb(30, 64, 175);
        public static readonly Color StepFill = Color.FromArgb(230, 238, 250);

        public static readonly Color SecondaryPressedFill = Color.FromArgb(238, 242, 247);
        public static readonly Color SecondaryPressedBorder = Color.FromArgb(148, 163, 184);
        public static readonly Color SubtleFill = Color.FromArgb(244, 247, 251);
        public static readonly Color MenuSelected = Color.FromArgb(239, 246, 255);
        public static readonly Color MenuSelectedBorder = Color.FromArgb(191, 219, 254);
    }

    internal static class Typography
    {
        public const string UiFontFamily = "Segoe UI";
        public const string UiFontFamilySemibold = "Segoe UI Semibold";
        public const string MonoFontFamily = "Consolas";

        public static Font Body(float size = 10F) => new(UiFontFamily, size, FontStyle.Regular);
        public static Font BodyStrong(float size = 10F) => new(UiFontFamilySemibold, size, FontStyle.Bold);
        public static Font Title(float size) => new(UiFontFamilySemibold, size, FontStyle.Bold);
        public static Font Mono(float size = 10F) => new(MonoFontFamily, size, FontStyle.Regular);
    }

    internal static class Spacing
    {
        public const int Xs = 6;
        public const int Sm = 8;
        public const int Md = 12;
        public const int Lg = 16;
        public const int Xl = 18;
        public const int Xxl = 24;
        public const int Xxxl = 28;
    }

    internal static class Sizes
    {
        public static readonly Size DashboardWindow = new(1320, 860);
        public static readonly Size HandshakeWindow = new(760, 560);
        public static readonly Size PromptWindow = new(520, 280);
        public static readonly Size StatusBadge = new(94, 30);
        public static readonly Size SupportBadge = new(108, 30);
        public static readonly Size PromptBadge = new(110, 28);
        public static readonly Size BrandMonogram = new(56, 56);
        public const int ButtonHeight = 48;
        public const int HeroCardHeight = 250;
        public const int TopBarHeight = 64;
        public const int FooterHeight = 76;
        public const int PromptFooterHeight = 56;
    }

    internal static class Icons
    {
        public static Bitmap ShieldBitmap => SystemIcons.Shield.ToBitmap();
        public static Icon FallbackFormIcon => SystemIcons.Application;
        public static Icon FallbackTrayIcon => SystemIcons.Shield;
    }

    internal static class Radius
    {
        public const int Sm = 10;
        public const int Md = 14;
        public const int Lg = 16;
        public const int Xl = 18;
        public const int Xxl = 20;
        public const int Hero = 24;
    }
}
