namespace SOTExam.Agent.UI;

internal static class Prompt
{
    public static string? Show(string title, string defaultValue)
    {
        var viewModel = PromptViewModelFactory.Create(title, defaultValue);

        using var form = new Form
        {
            Text = viewModel.WindowTitle,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedSingle,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            ClientSize = Theme.Sizes.PromptWindow,
            MinimumSize = Theme.Sizes.PromptWindow,
            BackColor = Theme.Colors.AppBackground,
            Font = Theme.Typography.Body(),
            Icon = UiComponents.LoadFormIcon()
        };

        var root = UiScaffold.CreateRoot(
            PromptLayout.RootPadding,
            PromptLayout.TopBarHeight,
            PromptLayout.HeroHeight,
            0,
            Theme.Sizes.PromptFooterHeight);

        var card = UiScaffold.BuildSectionCard(new Padding(Theme.Spacing.Xl));
        var fieldLabel = new Label
        {
            Text = viewModel.InputField.Label,
            Dock = DockStyle.Top,
            Height = PromptLayout.TitleHeight,
            Font = Theme.Typography.BodyStrong(),
            ForeColor = Theme.Colors.TextPrimary
        };
        var fieldHelper = new Label
        {
            Text = viewModel.InputField.HelperText,
            Dock = DockStyle.Bottom,
            Height = PromptLayout.HelperHeight,
            Font = Theme.Typography.Body(8.8F),
            ForeColor = Theme.Colors.TextMuted
        };
        var shell = UiScaffold.BuildFieldShell();
        var text = UiScaffold.CreateInput(viewModel.InputField);
        shell.Controls.Add(text);
        card.Controls.Add(fieldHelper);
        card.Controls.Add(shell);
        card.Controls.Add(fieldLabel);

        var cancel = UiScaffold.CreateActionButton(viewModel.CancelAction, ButtonStyle.Secondary, PromptLayout.CancelWidth);
        cancel.DialogResult = DialogResult.Cancel;
        var confirm = UiScaffold.CreateActionButton(viewModel.ConfirmAction, ButtonStyle.Primary, PromptLayout.ConfirmWidth);
        confirm.DialogResult = DialogResult.OK;
        var actions = UiScaffold.BuildActionRow(cancel, confirm);

        root.Controls.Add(UiScaffold.BuildTopBar(viewModel.TopBarTitle, viewModel.TopBarSubtitle), 0, 0);
        root.Controls.Add(UiScaffold.BuildHero(
            viewModel.HeroBadge,
            Theme.Sizes.PromptBadge,
            viewModel.HeroTitle,
            viewModel.HeroDescription,
            null,
            padding: new Padding(Theme.Spacing.Xl),
            titleSize: new Size(300, 34),
            descriptionSize: new Size(360, 40)), 0, 1);
        root.Controls.Add(card, 0, 2);
        root.Controls.Add(actions, 0, 3);
        form.Controls.Add(root);
        form.AcceptButton = confirm;
        form.CancelButton = cancel;

        return form.ShowDialog() == DialogResult.OK ? text.Text.Trim() : null;
    }
}
