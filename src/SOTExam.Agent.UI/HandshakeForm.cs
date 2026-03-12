namespace SOTExam.Agent.UI;

internal sealed class HandshakeForm : Form
{
    private readonly HandshakeFormViewModel _viewModel;
    private readonly TextBox _joinIntentToken;
    private readonly TextBox _deviceId;
    private readonly TextBox _backendBaseUrl;

    public string JoinIntentToken => _joinIntentToken.Text.Trim();
    public string DeviceId => _deviceId.Text.Trim();
    public string BackendBaseUrl => _backendBaseUrl.Text.Trim();

    public HandshakeForm()
    {
        _viewModel = HandshakeFormViewModelFactory.Create();
        _joinIntentToken = UiScaffold.CreateInput(_viewModel.JoinTokenField);
        _deviceId = UiScaffold.CreateInput(_viewModel.DeviceField);
        _backendBaseUrl = UiScaffold.CreateInput(_viewModel.BackendField);

        Text = _viewModel.WindowTitle;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = Theme.Sizes.HandshakeWindow;
        MinimumSize = Theme.Sizes.HandshakeWindow;
        BackColor = Theme.Colors.AppBackground;
        Font = Theme.Typography.Body();
        Icon = UiComponents.LoadFormIcon();

        Controls.Add(BuildRoot());
    }

    private Control BuildRoot()
    {
        var root = UiScaffold.CreateRoot(
            HandshakeLayout.RootPadding,
            Theme.Sizes.TopBarHeight,
            HandshakeLayout.HeroHeight,
            0,
            Theme.Sizes.FooterHeight);

        root.Controls.Add(BuildTopBar(), 0, 0);
        root.Controls.Add(BuildHero(), 0, 1);
        root.Controls.Add(BuildFormCard(), 0, 2);
        root.Controls.Add(BuildActions(), 0, 3);
        return root;
    }

    private Control BuildTopBar()
    {
        return UiScaffold.BuildTopBar(
            _viewModel.TopBarTitle,
            _viewModel.TopBarSubtitle,
            _viewModel.TopBarPillText);
    }

    private Control BuildHero()
    {
        var sideContent = new Panel();
        var checklistTitle = new Label
        {
            Text = _viewModel.ChecklistTitle,
            Dock = DockStyle.Top,
            Height = HandshakeLayout.ChecklistTitleHeight,
            Font = Theme.Typography.BodyStrong(11F),
            ForeColor = Theme.Colors.TextPrimary
        };
        var checklist = new Label
        {
            Text = _viewModel.ChecklistBody,
            Dock = DockStyle.Fill,
            Font = Theme.Typography.Body(9.3F),
            ForeColor = Theme.Colors.TextSecondary
        };
        sideContent.Controls.Add(checklist);
        sideContent.Controls.Add(checklistTitle);

        return UiScaffold.BuildHero(
            _viewModel.HeroBadge,
            Theme.Sizes.SupportBadge,
            _viewModel.HeroTitle,
            _viewModel.HeroDescription,
            sideContent,
            sideWidth: 240);
    }

    private Control BuildFormCard()
    {
        var card = UiScaffold.BuildSectionCard(new Padding(Theme.Spacing.Xxl), HandshakeLayout.FormCardMargin);
        var title = UiScaffold.CreateSectionTitle(_viewModel.CardTitle, HandshakeLayout.SectionTitleHeight);
        var helper = UiScaffold.CreateSectionHelper(_viewModel.CardHelper, HandshakeLayout.SectionHelperHeight);

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = HandshakeLayout.FormGridPadding
        };
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

        form.Controls.Add(UiScaffold.BuildFieldBlock(_viewModel.JoinTokenField, _joinIntentToken), 0, 0);
        form.Controls.Add(UiScaffold.BuildFieldBlock(_viewModel.DeviceField, _deviceId), 0, 1);
        form.Controls.Add(UiScaffold.BuildFieldBlock(_viewModel.BackendField, _backendBaseUrl), 0, 2);

        card.Controls.Add(form);
        card.Controls.Add(helper);
        card.Controls.Add(title);
        return card;
    }

    private Control BuildActions()
    {
        var cancel = UiScaffold.CreateActionButton(_viewModel.CancelAction, ButtonStyle.Secondary, HandshakeLayout.ActionCancelWidth);
        cancel.DialogResult = DialogResult.Cancel;

        var run = UiScaffold.CreateActionButton(_viewModel.ConfirmAction, ButtonStyle.Primary, HandshakeLayout.ActionConfirmWidth);
        run.DialogResult = DialogResult.OK;

        var actions = UiScaffold.BuildActionRow(cancel, run);
        actions.Margin = HandshakeLayout.ActionMargin;

        AcceptButton = run;
        CancelButton = cancel;
        return actions;
    }
}
