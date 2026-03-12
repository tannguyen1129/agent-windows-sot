using System.Diagnostics;

namespace SOTExam.Agent.UI;

internal sealed class ControlPanelForm : Form
{
    private readonly Label _statusBadge;
    private readonly Label _headline;
    private readonly Label _subhead;
    private readonly Label _lastCheckedValue;
    private readonly Label _impactLabel;
    private readonly Label _actionIntro;
    private readonly Label[] _actionSteps;
    private readonly Label _actionSupportNote;
    private readonly Label _deviceValue;
    private readonly Label _sessionValue;
    private readonly Label _updatedValue;
    private readonly LinkLabel _bridgeValue;
    private readonly Label _versionValue;
    private readonly Label _logsValue;
    private readonly Label _brandMonogram;
    private readonly PictureBox _brandLogo;
    private readonly string _logoPath;

    private readonly TableLayoutPanel _root;
    private readonly TableLayoutPanel _topBarLayout;
    private readonly TableLayoutPanel _topBarTitleStack;
    private readonly SurfacePanel _summaryPill;
    private readonly SurfacePanel _heroSection;
    private readonly TableLayoutPanel _heroShell;
    private readonly SurfacePanel _heroBrandCard;
    private readonly TableLayoutPanel _heroBrandIdentity;
    private readonly Panel _heroBrandMediaHost;
    private readonly TableLayoutPanel _bodyLayout;
    private readonly SurfacePanel _actionCard;
    private readonly SurfacePanel _detailsCard;
    private readonly FlowLayoutPanel _stepsPanel;
    private readonly TableLayoutPanel _detailsGrid;
    private readonly Control[] _detailTiles;
    private readonly TableLayoutPanel _footerLayout;
    private readonly ModernButton _refreshButton;
    private readonly ModernButton _openLogsButton;
    private readonly ModernButton _hideButton;
    private readonly ModernButton _closeButton;

    public event Func<Task>? RefreshRequested;
    public event Action? ExitRequested;

    public bool AllowClose { get; set; }

    private DashboardResponsiveMode _layoutMode;
    private bool _layoutInitialized;

    public ControlPanelForm()
    {
        _logoPath = Path.Combine(AppContext.BaseDirectory, "logo-sot-vdi.png");

        Text = UiCopy.App.Name;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(860, 680);
        ClientSize = Theme.Sizes.DashboardWindow;
        BackColor = Theme.Colors.AppBackground;
        Font = Theme.Typography.Body();
        Icon = UiComponents.LoadFormIcon();
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;

        _statusBadge = UiComponents.CreateStatusBadge();
        _headline = new Label
        {
            Dock = DockStyle.Top,
            Height = DashboardLayout.HeroHeadlineHeight,
            Font = Theme.Typography.Title(30F),
            ForeColor = Theme.Colors.TextOnDark,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.BottomLeft
        };
        _subhead = new Label
        {
            Dock = DockStyle.Top,
            Height = DashboardLayout.HeroDescriptionHeight,
            Font = Theme.Typography.Body(12F),
            ForeColor = Theme.Colors.TextOnDarkSecondary,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.TopLeft
        };
        _lastCheckedValue = new Label
        {
            Dock = DockStyle.Top,
            Height = DashboardLayout.HeroMetaHeight,
            Font = Theme.Typography.Body(9.5F),
            ForeColor = Theme.Colors.TextOnDarkMuted,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _impactLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = Theme.Typography.BodyStrong(11F),
            ForeColor = Theme.Colors.TextPrimary,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Theme.Colors.SurfaceSubtle
        };
        _actionIntro = new Label
        {
            Dock = DockStyle.Top,
            Height = DashboardLayout.ActionIntroHeight,
            Font = Theme.Typography.Body(10.5F),
            ForeColor = Theme.Colors.TextSecondary,
            BackColor = Theme.Colors.Surface,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _actionSteps = Enumerable.Range(0, 3)
            .Select(_ => new Label
            {
                AutoSize = true,
                Font = Theme.Typography.BodyStrong(10.5F),
                ForeColor = Theme.Colors.TextPrimary,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                TextAlign = ContentAlignment.TopLeft
            })
            .ToArray();
        _actionSupportNote = new Label
        {
            Dock = DockStyle.Top,
            Height = DashboardLayout.ActionSupportNoteHeight,
            Font = Theme.Typography.Body(9.5F),
            ForeColor = Theme.Colors.Primary,
            BackColor = Theme.Colors.Surface,
            TextAlign = ContentAlignment.TopLeft
        };

        _deviceValue = UiComponents.CreateValueLabel();
        _sessionValue = UiComponents.CreateValueLabel();
        _updatedValue = UiComponents.CreateValueLabel();
        _bridgeValue = UiComponents.CreateBridgeLink();
        _versionValue = UiComponents.CreateValueLabel();
        _logsValue = UiComponents.CreateValueLabel();

        _brandMonogram = new Label
        {
            AutoSize = false,
            Size = Theme.Sizes.BrandMonogram,
            Text = "S",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Theme.Typography.Title(16F),
            ForeColor = Theme.Colors.BrandText,
            BackColor = Theme.Colors.BrandFill
        };
        UiChrome.ApplyRoundedRegion(_brandMonogram, Theme.Radius.Lg);

        _brandLogo = new PictureBox
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Colors.SurfaceMuted,
            SizeMode = PictureBoxSizeMode.Zoom,
            Visible = false
        };
        TryLoadLogo();

        _topBarTitleStack = BuildTopBarTitleStack();
        _summaryPill = BuildSummaryPill();
        _topBarLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, DashboardLayout.TopBarBottomMargin),
            BackColor = Color.Transparent
        };

        _heroBrandMediaHost = new Panel
        {
            BackColor = Theme.Colors.SurfaceMuted,
            Margin = new Padding(0)
        };
        AttachBrandMedia();
        _heroBrandIdentity = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            BackColor = Theme.Colors.SurfaceMuted
        };
        _heroBrandCard = BuildHeroBrandCard();
        _heroShell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        _heroSection = new SurfacePanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = DashboardLayout.HeroPadding,
            FillColor = Theme.Colors.HeroStart,
            FillColor2 = Theme.Colors.HeroEnd,
            UseGradient = true,
            BorderColor = Theme.Colors.BorderHero,
            Radius = Theme.Radius.Hero
        };
        _heroSection.Controls.Add(_heroShell);

        _stepsPanel = BuildStepsPanel();
        _actionCard = BuildActionCard();
        _detailsGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = DashboardLayout.DetailsGridPadding,
            BackColor = Theme.Colors.Surface
        };
        _detailTiles =
        [
            CreateDetailTile(UiCopy.Dashboard.Device, _deviceValue),
            CreateDetailTile(UiCopy.Dashboard.Session, _sessionValue),
            CreateDetailTile(UiCopy.Dashboard.Updated, _updatedValue),
            CreateDetailTile(UiCopy.Dashboard.Version, _versionValue),
            CreateDetailTile(UiCopy.Dashboard.Bridge, _bridgeValue),
            CreateDetailTile(UiCopy.Dashboard.Logs, _logsValue)
        ];
        _detailsCard = BuildDetailsCard();

        _refreshButton = UiComponents.CreateDashboardButton(UiCopy.Actions.RefreshStatus, ButtonStyle.Primary, async (_, _) => await InvokeActionAsync(RefreshRequested));
        _openLogsButton = UiComponents.CreateDashboardButton(UiCopy.Actions.OpenLogs, ButtonStyle.Secondary, (_, _) => OpenLogsFolder());
        _hideButton = UiComponents.CreateDashboardButton(UiCopy.Actions.HideApp, ButtonStyle.Subtle, (_, _) => Hide());
        _closeButton = UiComponents.CreateDashboardButton(UiCopy.Actions.ExitApp, ButtonStyle.DangerSubtle, (_, _) => RequestExit());
        _footerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = DashboardLayout.FooterMargin,
            BackColor = Color.Transparent
        };

        _bodyLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = DashboardLayout.BodyMargin,
            BackColor = Color.Transparent
        };

        _root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = BackColor,
            Padding = DashboardLayout.RootPadding,
            ColumnCount = 1,
            RowCount = 4
        };
        _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _root.Controls.Add(_topBarLayout, 0, 0);
        _root.Controls.Add(_heroSection, 0, 1);
        _root.Controls.Add(_bodyLayout, 0, 2);
        _root.Controls.Add(_footerLayout, 0, 3);

        Controls.Add(_root);

        ApplyResponsiveLayout();
        Resize += (_, _) => ApplyResponsiveLayout();

        UpdateState(UiCopy.Tray.Initializing, null);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!AllowClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _brandLogo.Image?.Dispose();
            _brandLogo.Image = null;
        }

        base.Dispose(disposing);
    }

    public void UpdateState(string status, string? activeSessionId)
    {
        var viewModel = DashboardViewModelFactory.Create(status, activeSessionId);

        ApplyStatusTheme(
            badgeText: viewModel.Status.Copy.BadgeText,
            badgeBackColor: viewModel.Status.Palette.BadgeBackColor,
            badgeForeColor: viewModel.Status.Palette.BadgeForeColor,
            title: viewModel.Status.Copy.Title,
            description: viewModel.Status.Copy.Description,
            impact: viewModel.Status.Copy.Impact,
            actionIntro: viewModel.Status.Copy.ActionIntro,
            supportNote: viewModel.Status.Copy.SupportNote,
            steps: viewModel.Status.Copy.Steps);

        _lastCheckedValue.Text = viewModel.LastCheckedText;
        _deviceValue.Text = viewModel.DeviceName;
        _sessionValue.Text = viewModel.SessionText;
        _updatedValue.Text = viewModel.UpdatedText;
        _bridgeValue.Text = viewModel.BridgeUrl;
        _versionValue.Text = viewModel.VersionText;
        _logsValue.Text = viewModel.LogsPath;
    }

    private TableLayoutPanel BuildTopBarTitleStack()
    {
        var titleStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            BackColor = Color.Transparent
        };
        titleStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        titleStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        titleStack.Controls.Add(new Label
        {
            Text = UiCopy.App.Name,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Title(20F),
            ForeColor = Theme.Colors.TextPrimary,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);
        titleStack.Controls.Add(new Label
        {
            Text = UiCopy.App.SystemName,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Body(10.5F),
            ForeColor = Theme.Colors.TextSecondary,
            TextAlign = ContentAlignment.TopLeft
        }, 0, 1);
        return titleStack;
    }

    private SurfacePanel BuildSummaryPill()
    {
        var pill = new SurfacePanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(Theme.Spacing.Lg, 10, Theme.Spacing.Lg, 10),
            FillColor = Theme.Colors.Surface,
            BorderColor = Theme.Colors.Border,
            Radius = Theme.Radius.Xl
        };
        var shieldIcon = new PictureBox
        {
            Image = Theme.Icons.ShieldBitmap,
            SizeMode = PictureBoxSizeMode.Zoom,
            Dock = DockStyle.Left,
            Width = DashboardLayout.SummaryIconWidth
        };
        var summaryText = new Label
        {
            Text = UiCopy.App.BrandSummary,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Body(10F),
            ForeColor = Theme.Colors.TextSecondary,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft
        };
        pill.Controls.Add(summaryText);
        pill.Controls.Add(shieldIcon);
        return pill;
    }

    private SurfacePanel BuildHeroBrandCard()
    {
        var card = new SurfacePanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(DashboardLayout.HeroBrandPanelPadding),
            FillColor = Theme.Colors.SurfaceMuted,
            BorderColor = Theme.Colors.BorderBrand,
            Radius = Theme.Radius.Xxl
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Theme.Colors.SurfaceMuted
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.HeroBrandTitleHeight));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.HeroBrandIdentityHeight));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.HeroBrandBodyTextHeight));
        layout.Controls.Add(new Label
        {
            Text = UiCopy.App.SystemName,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.BodyStrong(13F),
            ForeColor = Theme.Colors.TextPrimary,
            BackColor = Theme.Colors.SurfaceMuted,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        layout.Controls.Add(_heroBrandIdentity, 0, 1);
        layout.Controls.Add(new Label
        {
            Text = "Local gateway readiness and bridge diagnostics.",
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Body(9.5F),
            ForeColor = Theme.Colors.TextMuted,
            BackColor = Theme.Colors.SurfaceMuted,
            TextAlign = ContentAlignment.TopLeft
        }, 0, 2);
        card.Controls.Add(layout);
        return card;
    }

    private SurfacePanel BuildActionCard()
    {
        var card = UiScaffold.BuildSectionCard(DashboardLayout.CardPadding);
        card.AutoScroll = false;
        card.Controls.Add(BuildActionContent());
        return card;
    }

    private Control BuildActionContent()
    {
        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.Transparent
        };
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.SectionTitleHeight));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        content.Controls.Add(new Label
        {
            Text = UiCopy.Dashboard.ActionRequired,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Title(16F),
            ForeColor = Theme.Colors.TextPrimary,
            BackColor = Theme.Colors.Surface,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var impactCard = UiScaffold.BuildDetailTile();
        impactCard.Dock = DockStyle.Fill;
        impactCard.Margin = DashboardLayout.ImpactCardMargin;
        var impactLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        impactLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.ImpactCaptionHeight));
        impactLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        impactLayout.Controls.Add(new Label
        {
            Text = UiCopy.Dashboard.CurrentImpact,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Body(9F),
            ForeColor = Theme.Colors.TextMuted,
            BackColor = Theme.Colors.SurfaceSubtle,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        impactLayout.Controls.Add(_impactLabel, 0, 1);
        impactCard.Controls.Add(impactLayout);

        _actionSupportNote.Margin = new Padding(0, Theme.Spacing.Sm, 0, 0);
        content.Controls.Add(impactCard, 0, 1);
        content.Controls.Add(_actionIntro, 0, 2);
        content.Controls.Add(_stepsPanel, 0, 3);
        content.Controls.Add(_actionSupportNote, 0, 4);
        return content;
    }

    private FlowLayoutPanel BuildStepsPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = DashboardLayout.StepPanelPadding,
            Margin = new Padding(0),
            BackColor = Color.Transparent
        };

        for (var index = 0; index < _actionSteps.Length; index++)
        {
            panel.Controls.Add(UiScaffold.BuildNumberedStepRow(index + 1, _actionSteps[index]));
        }

        return panel;
    }

    private SurfacePanel BuildDetailsCard()
    {
        var card = UiScaffold.BuildSectionCard(DashboardLayout.CardPadding);
        card.AutoScroll = true;
        card.Controls.Add(BuildDetailsContent());
        return card;
    }

    private Control BuildDetailsContent()
    {
        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.SectionTitleHeight));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.SectionHelperHeight));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        content.Controls.Add(new Label
        {
            Text = UiCopy.Dashboard.MachineDetails,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Title(17F),
            ForeColor = Theme.Colors.TextPrimary,
            BackColor = Theme.Colors.Surface,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        content.Controls.Add(new Label
        {
            Text = UiCopy.Dashboard.MachineDetailsHint,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Body(9.5F),
            ForeColor = Theme.Colors.TextMuted,
            BackColor = Theme.Colors.Surface,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);
        content.Controls.Add(_detailsGrid, 0, 2);
        return content;
    }

    private Control CreateDetailTile(string label, Control valueControl)
    {
        var tile = UiScaffold.BuildDetailTile();
        tile.Padding = DashboardLayout.DetailTilePadding;

        var tileLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Theme.Colors.SurfaceSubtle
        };
        tileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.DetailLabelHeight));
        tileLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tileLayout.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Body(9F),
            ForeColor = Theme.Colors.TextMuted,
            BackColor = Theme.Colors.SurfaceSubtle,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        valueControl.Dock = DockStyle.Fill;
        valueControl.Margin = new Padding(0);
        tileLayout.Controls.Add(valueControl, 0, 1);
        tile.Controls.Add(tileLayout);
        return tile;
    }

    private void ApplyStatusTheme(
        string badgeText,
        Color badgeBackColor,
        Color badgeForeColor,
        string title,
        string description,
        string impact,
        string actionIntro,
        string supportNote,
        string[] steps)
    {
        _statusBadge.Text = badgeText;
        _statusBadge.BackColor = badgeBackColor;
        _statusBadge.ForeColor = badgeForeColor;
        _headline.Text = title;
        _subhead.Text = description;
        _impactLabel.Text = impact;
        _actionIntro.Text = actionIntro;
        _actionSupportNote.Text = supportNote;

        for (var index = 0; index < _actionSteps.Length; index++)
        {
            _actionSteps[index].Text = steps[index];
        }

        UpdateStepWrapping();
    }

    private void ApplyResponsiveLayout()
    {
        var mode = ResolveResponsiveMode(ClientSize.Width);
        if (_layoutInitialized && mode == _layoutMode)
        {
            UpdateStepWrapping();
            return;
        }

        SuspendLayout();
        _root.SuspendLayout();
        _topBarLayout.SuspendLayout();
        _heroShell.SuspendLayout();
        _heroBrandIdentity.SuspendLayout();
        _bodyLayout.SuspendLayout();
        _detailsGrid.SuspendLayout();
        _footerLayout.SuspendLayout();

        ConfigureRoot(mode);
        ConfigureTopBar(mode);
        ConfigureHero(mode);
        ConfigureHeroBrand(mode);
        ConfigureBody(mode);
        ConfigureDetails(mode);
        ConfigureFooter(mode);

        _footerLayout.ResumeLayout(true);
        _detailsGrid.ResumeLayout(true);
        _bodyLayout.ResumeLayout(true);
        _heroBrandIdentity.ResumeLayout(true);
        _heroShell.ResumeLayout(true);
        _topBarLayout.ResumeLayout(true);
        _root.ResumeLayout(true);
        ResumeLayout(true);

        _layoutInitialized = true;
        _layoutMode = mode;
        UpdateStepWrapping();
    }

    private void ConfigureRoot(DashboardResponsiveMode mode)
    {
        _root.RowStyles.Clear();
        _root.RowStyles.Add(new RowStyle(SizeType.Absolute, mode == DashboardResponsiveMode.Narrow ? DashboardLayout.CompactTopBarHeight : DashboardLayout.TopBarHeight));
        _root.RowStyles.Add(new RowStyle(SizeType.Absolute, mode switch
        {
            DashboardResponsiveMode.Wide => DashboardLayout.HeroWideHeight,
            DashboardResponsiveMode.Compact => DashboardLayout.HeroCompactHeight,
            _ => DashboardLayout.HeroNarrowHeight
        }));
        _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _root.RowStyles.Add(new RowStyle(SizeType.Absolute, mode == DashboardResponsiveMode.Wide
            ? DashboardLayout.FooterWideHeight
            : DashboardLayout.FooterCompactHeight));
    }

    private void ConfigureTopBar(DashboardResponsiveMode mode)
    {
        _topBarLayout.Controls.Clear();
        _topBarLayout.ColumnStyles.Clear();
        _topBarLayout.RowStyles.Clear();

        if (mode == DashboardResponsiveMode.Narrow)
        {
            _topBarLayout.ColumnCount = 1;
            _topBarLayout.RowCount = 2;
            _topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _topBarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            _topBarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            _summaryPill.Margin = new Padding(0, Theme.Spacing.Sm, 0, 0);
            _topBarLayout.Controls.Add(_topBarTitleStack, 0, 0);
            _topBarLayout.Controls.Add(_summaryPill, 0, 1);
        }
        else
        {
            _topBarLayout.ColumnCount = 2;
            _topBarLayout.RowCount = 1;
            _topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, mode == DashboardResponsiveMode.Wide
                ? DashboardLayout.SummaryPillWidth
                : DashboardLayout.SummaryPillCompactWidth));
            _topBarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _summaryPill.Margin = new Padding(Theme.Spacing.Xl, 0, 0, 0);
            _topBarLayout.Controls.Add(_topBarTitleStack, 0, 0);
            _topBarLayout.Controls.Add(_summaryPill, 1, 0);
        }
    }

    private void ConfigureHero(DashboardResponsiveMode mode)
    {
        _heroShell.Controls.Clear();
        _heroShell.ColumnStyles.Clear();
        _heroShell.RowStyles.Clear();

        var heroContent = BuildHeroContent();

        if (mode == DashboardResponsiveMode.Wide)
        {
            _heroShell.ColumnCount = 2;
            _heroShell.RowCount = 1;
            _heroShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _heroShell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, DashboardLayout.HeroBrandPanelWidth));
            _heroShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            heroContent.Margin = new Padding(0, 0, Theme.Spacing.Xl, 0);
            _heroShell.Controls.Add(heroContent, 0, 0);
            _heroShell.Controls.Add(_heroBrandCard, 1, 0);
        }
        else
        {
            _heroShell.ColumnCount = 1;
            _heroShell.RowCount = 2;
            _heroShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _heroShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _heroShell.RowStyles.Add(new RowStyle(SizeType.Absolute, mode == DashboardResponsiveMode.Compact ? 128 : 148));
            heroContent.Margin = new Padding(0, 0, 0, Theme.Spacing.Lg);
            _heroShell.Controls.Add(heroContent, 0, 0);
            _heroShell.Controls.Add(_heroBrandCard, 0, 1);
        }

        _headline.Font = Theme.Typography.Title(mode == DashboardResponsiveMode.Narrow ? 24F : 30F);
        _subhead.Font = Theme.Typography.Body(mode == DashboardResponsiveMode.Narrow ? 11F : 12F);
    }

    private TableLayoutPanel BuildHeroContent()
    {
        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Margin = new Padding(0),
            BackColor = Color.Transparent
        };
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.Sizes.StatusBadge.Height));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.HeroHeadlineHeight));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.HeroDescriptionHeight));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.HeroMetaHeight));

        _statusBadge.Dock = DockStyle.Left;
        _statusBadge.Margin = new Padding(0, 0, 0, Theme.Spacing.Md);
        _headline.Margin = new Padding(0);
        _subhead.Margin = new Padding(0, Theme.Spacing.Xs, 0, Theme.Spacing.Sm);
        _lastCheckedValue.Margin = new Padding(0);

        left.Controls.Add(_statusBadge, 0, 0);
        left.Controls.Add(_headline, 0, 1);
        left.Controls.Add(_subhead, 0, 2);
        left.Controls.Add(_lastCheckedValue, 0, 3);
        return left;
    }

    private void ConfigureHeroBrand(DashboardResponsiveMode mode)
    {
        _heroBrandIdentity.Controls.Clear();
        _heroBrandIdentity.ColumnStyles.Clear();
        _heroBrandIdentity.RowStyles.Clear();

        var text = BuildHeroBrandText();
        _heroBrandMediaHost.Width = mode == DashboardResponsiveMode.Narrow
            ? DashboardLayout.HeroBrandMediaNarrow
            : DashboardLayout.HeroBrandMediaWide;
        _heroBrandMediaHost.Height = 56;

        if (mode == DashboardResponsiveMode.Narrow)
        {
            _heroBrandIdentity.ColumnCount = 1;
            _heroBrandIdentity.RowCount = 2;
            _heroBrandIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _heroBrandIdentity.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            _heroBrandIdentity.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            _heroBrandMediaHost.Margin = new Padding(0, 0, 0, Theme.Spacing.Sm);
            text.Margin = new Padding(0);
            _heroBrandIdentity.Controls.Add(_heroBrandMediaHost, 0, 0);
            _heroBrandIdentity.Controls.Add(text, 0, 1);
        }
        else
        {
            _heroBrandIdentity.ColumnCount = 2;
            _heroBrandIdentity.RowCount = 1;
            _heroBrandIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _heroBrandMediaHost.Width));
            _heroBrandIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _heroBrandIdentity.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _heroBrandMediaHost.Margin = new Padding(0);
            text.Margin = DashboardLayout.HeroBrandTextMargin;
            _heroBrandIdentity.Controls.Add(_heroBrandMediaHost, 0, 0);
            _heroBrandIdentity.Controls.Add(text, 1, 0);
        }
    }

    private TableLayoutPanel BuildHeroBrandText()
    {
        var text = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Theme.Colors.SurfaceMuted
        };
        text.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.HeroBrandNameHeight));
        text.RowStyles.Add(new RowStyle(SizeType.Absolute, DashboardLayout.HeroBrandMetaHeight));
        text.Controls.Add(new Label
        {
            Text = UiCopy.App.Name,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Title(16F),
            ForeColor = Theme.Colors.BrandText,
            BackColor = Theme.Colors.SurfaceMuted,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);
        text.Controls.Add(new Label
        {
            Text = "Desktop agent",
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Body(9F),
            ForeColor = Theme.Colors.TextSecondary,
            BackColor = Theme.Colors.SurfaceMuted,
            TextAlign = ContentAlignment.TopLeft
        }, 0, 1);
        return text;
    }

    private void ConfigureBody(DashboardResponsiveMode mode)
    {
        _bodyLayout.Controls.Clear();
        _bodyLayout.ColumnStyles.Clear();
        _bodyLayout.RowStyles.Clear();

        if (mode == DashboardResponsiveMode.Wide)
        {
            _bodyLayout.ColumnCount = 2;
            _bodyLayout.RowCount = 1;
            _bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _actionCard.Margin = DashboardLayout.LeftCardMargin;
            _detailsCard.Margin = DashboardLayout.RightCardMargin;
            _bodyLayout.Controls.Add(_actionCard, 0, 0);
            _bodyLayout.Controls.Add(_detailsCard, 1, 0);
        }
        else
        {
            _bodyLayout.ColumnCount = 1;
            _bodyLayout.RowCount = 2;
            _bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            _bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            _actionCard.Margin = DashboardLayout.StackedTopCardMargin;
            _detailsCard.Margin = DashboardLayout.StackedBottomCardMargin;
            _bodyLayout.Controls.Add(_actionCard, 0, 0);
            _bodyLayout.Controls.Add(_detailsCard, 0, 1);
        }
    }

    private void ConfigureDetails(DashboardResponsiveMode mode)
    {
        _detailsGrid.Controls.Clear();
        _detailsGrid.ColumnStyles.Clear();
        _detailsGrid.RowStyles.Clear();

        var singleColumn = mode == DashboardResponsiveMode.Narrow;
        var columns = singleColumn ? 1 : 2;
        var rows = singleColumn ? _detailTiles.Length : _detailTiles.Length / 2;

        _detailsGrid.ColumnCount = columns;
        _detailsGrid.RowCount = rows;

        for (var column = 0; column < columns; column++)
        {
            _detailsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columns));
        }

        for (var row = 0; row < rows; row++)
        {
            _detailsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));
        }

        for (var index = 0; index < _detailTiles.Length; index++)
        {
            var row = singleColumn ? index : index / 2;
            var column = singleColumn ? 0 : index % 2;
            _detailTiles[index].Margin = ResolveDetailTileMargin(column, row, columns);
            _detailsGrid.Controls.Add(_detailTiles[index], column, row);
        }
    }

    private void ConfigureFooter(DashboardResponsiveMode mode)
    {
        _footerLayout.Controls.Clear();
        _footerLayout.ColumnStyles.Clear();
        _footerLayout.RowStyles.Clear();

        if (mode == DashboardResponsiveMode.Wide)
        {
            _footerLayout.ColumnCount = 4;
            _footerLayout.RowCount = 1;
            for (var index = 0; index < 4; index++)
            {
                _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            }
            _footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            AddFooterButton(_refreshButton, 0, 0, false);
            AddFooterButton(_openLogsButton, 1, 0, true);
            AddFooterButton(_hideButton, 2, 0, true);
            AddFooterButton(_closeButton, 3, 0, true);
        }
        else
        {
            _footerLayout.ColumnCount = 2;
            _footerLayout.RowCount = 2;
            _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            _footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            AddFooterButton(_refreshButton, 0, 0, false);
            AddFooterButton(_openLogsButton, 1, 0, true);
            AddFooterButton(_hideButton, 0, 1, false);
            AddFooterButton(_closeButton, 1, 1, true);
        }
    }

    private void AddFooterButton(Control button, int column, int row, bool leftGap)
    {
        button.Margin = new Padding(leftGap ? Theme.Spacing.Sm : 0, row == 0 ? 0 : Theme.Spacing.Sm, 0, 0);
        _footerLayout.Controls.Add(button, column, row);
    }

    private static Padding ResolveDetailTileMargin(int column, int row, int columnCount)
    {
        var left = column == 0 ? 0 : Theme.Spacing.Sm;
        var right = column == columnCount - 1 ? 0 : Theme.Spacing.Sm;
        var top = row == 0 ? 0 : Theme.Spacing.Sm;
        return new Padding(left, top, right, 0);
    }

    private DashboardResponsiveMode ResolveResponsiveMode(int width)
    {
        return width switch
        {
            < DashboardLayout.NarrowBreakpoint => DashboardResponsiveMode.Narrow,
            < DashboardLayout.WideBreakpoint => DashboardResponsiveMode.Compact,
            _ => DashboardResponsiveMode.Wide
        };
    }

    private void UpdateStepWrapping()
    {
        var availableWidth = _actionCard.ClientSize.Width;
        if (availableWidth <= 0)
        {
            availableWidth = _layoutMode == DashboardResponsiveMode.Wide
                ? DashboardLayout.StepTextWidthWide
                : DashboardLayout.StepTextWidthNarrow;
        }

        var maxTextWidth = Math.Max(
            _layoutMode == DashboardResponsiveMode.Wide ? DashboardLayout.StepTextWidthWide : DashboardLayout.StepTextWidthNarrow,
            availableWidth - (DashboardLayout.CardPadding.Horizontal + 90));

        foreach (var label in _actionSteps)
        {
            label.MaximumSize = new Size(maxTextWidth, 0);
        }

        _stepsPanel.Width = Math.Max(0, availableWidth - DashboardLayout.CardPadding.Horizontal);
        _stepsPanel.PerformLayout();
    }

    private async Task InvokeActionAsync(Func<Task>? action)
    {
        if (action is null)
        {
            return;
        }

        Enabled = false;
        try
        {
            await action.Invoke();
        }
        finally
        {
            Enabled = true;
        }
    }

    private void AttachBrandMedia()
    {
        _heroBrandMediaHost.Controls.Clear();
        if (_brandLogo.Visible)
        {
            _heroBrandMediaHost.Controls.Add(_brandLogo);
            return;
        }

        _brandMonogram.Dock = DockStyle.Left;
        _heroBrandMediaHost.Controls.Add(_brandMonogram);
    }

    private void TryLoadLogo()
    {
        if (!File.Exists(_logoPath))
        {
            return;
        }

        try
        {
            using var stream = File.OpenRead(_logoPath);
            using var loaded = Image.FromStream(stream);
            _brandLogo.Image = new Bitmap(loaded);
            _brandLogo.Visible = true;
        }
        catch
        {
            _brandLogo.Visible = false;
        }
    }

    private void RequestExit()
    {
        var result = MessageBox.Show(
            UiCopy.Actions.ExitConfirmationBody,
            UiCopy.Actions.ExitConfirmationTitle,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (result == DialogResult.Yes)
        {
            ExitRequested?.Invoke();
        }
    }

    private static void OpenLogsFolder()
    {
        try
        {
            var path = UiCopy.App.LogsPath;
            Directory.CreateDirectory(path);
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = path,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"{UiCopy.Actions.OpenLogsFailed}\n\n{ex.Message}",
                UiCopy.Actions.OpenLogs,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private enum DashboardResponsiveMode
    {
        Wide,
        Compact,
        Narrow
    }
}
