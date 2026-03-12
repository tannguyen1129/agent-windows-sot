namespace SOTExam.Agent.UI;

internal static class DashboardLayout
{
    public const int WideBreakpoint = 1280;
    public const int NarrowBreakpoint = 940;

    public static readonly Padding RootPadding = new(Theme.Spacing.Xxl);
    public const int RootGap = 18;

    public const int TopBarBottomMargin = 12;
    public const int TopBarHeight = 76;
    public const int SummaryPillWidth = 320;
    public const int SummaryPillCompactWidth = 280;
    public const int SummaryIconWidth = 28;
    public const int CompactTopBarHeight = 132;

    public static readonly Padding HeroPadding = new(32, 28, 32, 28);
    public const int HeroWideHeight = 264;
    public const int HeroCompactHeight = 352;
    public const int HeroNarrowHeight = 392;
    public const int HeroBrandPanelWidth = 300;
    public const int HeroBrandPanelPadding = 22;
    public const int HeroHeadlineHeight = 80;
    public const int HeroDescriptionHeight = 72;
    public const int HeroMetaHeight = 28;
    public const int HeroBrandTitleHeight = 28;
    public const int HeroBrandIdentityHeight = 84;
    public const int HeroBrandBodyTextHeight = 54;
    public const int HeroBrandMediaWide = 132;
    public const int HeroBrandMediaNarrow = 108;
    public const int HeroBrandNameHeight = 28;
    public const int HeroBrandMetaHeight = 20;
    public static readonly Padding HeroBrandTextMargin = new(12, 0, 0, 0);

    public static readonly Padding BodyMargin = new(0, Theme.Spacing.Xl, 0, 0);
    public static readonly Padding CardPadding = new(Theme.Spacing.Xxl);
    public static readonly Padding LeftCardMargin = new(0, 0, 10, 0);
    public static readonly Padding RightCardMargin = new(10, 0, 0, 0);
    public static readonly Padding StackedTopCardMargin = new(0, 0, 0, 10);
    public static readonly Padding StackedBottomCardMargin = new(0);

    public const int ActionIntroHeight = 30;
    public const int ActionSupportNoteHeight = 42;
    public const int ImpactCardHeight = 84;
    public const int ImpactCaptionHeight = 20;
    public static readonly Padding ImpactCardMargin = new(0, 0, 0, Theme.Spacing.Lg);
    public static readonly Padding StepPanelPadding = new(0, 10, 0, 0);
    public const int StepTextWidthWide = 520;
    public const int StepTextWidthNarrow = 320;

    public const int SectionTitleHeight = 42;
    public const int SectionHelperHeight = 30;
    public static readonly Padding DetailsGridPadding = new(0, 14, 0, 0);
    public const int DetailLabelHeight = 20;
    public static readonly Padding DetailTilePadding = new(Theme.Spacing.Lg, 16, Theme.Spacing.Lg, 16);

    public static readonly Padding FooterMargin = new(0, Theme.Spacing.Xl, 0, 0);
    public const int FooterWideHeight = 52;
    public const int FooterCompactHeight = 110;
}
