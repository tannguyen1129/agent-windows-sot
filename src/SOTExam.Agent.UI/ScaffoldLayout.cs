namespace SOTExam.Agent.UI;

internal static class ScaffoldLayout
{
    public const int TopBarTitleWidth = 340;
    public const int TopBarPillWidth = 220;
    public const int TopBarTitleHeight = 30;
    public const int TopBarSubtitleHeight = 22;
    public const float TopBarPillFontSize = 9F;

    public static readonly Padding HeroPadding = new(Theme.Spacing.Xxl);
    public const int HeroSideWidth = 240;
    public static readonly Size HeroTitleSize = new(360, 42);
    public static readonly Point HeroTitleLocation = new(0, 44);
    public static readonly Size HeroDescriptionSize = new(400, 52);
    public static readonly Point HeroDescriptionLocation = new(0, 92);
    public const float HeroBadgeFontSize = 9.5F;
    public const float HeroDescriptionFontSize = 10.5F;
    public static readonly Padding HeroSidePadding = new(Theme.Spacing.Xl);

    public const int FieldTitleHeight = 20;
    public const int FieldHelperHeight = 18;
    public const float FieldHelperFontSize = 8.8F;
    public static readonly Padding FieldBlockMargin = new(0, 0, 0, Theme.Spacing.Md);
    public static readonly Padding FieldShellMargin = new(0, Theme.Spacing.Sm, 0, Theme.Spacing.Xs);
    public static readonly Padding FieldShellPadding = new(Theme.Spacing.Md, 10, Theme.Spacing.Md, Theme.Spacing.Sm);
    public const float FieldInputFontSize = 10.5F;

    public static readonly Padding DetailTilePadding = new(Theme.Spacing.Lg, 14, Theme.Spacing.Lg, 14);
    public const int StepRowHeight = 46;
    public static readonly Size StepBulletSize = new(32, 32);
    public static readonly Point StepBulletLocation = new(0, 0);
    public static readonly Point StepTextLocation = new(44, 1);
    public const float StepBulletFontSize = 9.5F;

    public static readonly Padding ActionButtonMargin = new(Theme.Spacing.Sm, 0, 0, 0);
    public const int SectionTitleHeight = 34;
    public const int SectionHelperHeight = 24;
    public const float SectionHelperFontSize = 9.5F;
}
