using System.Windows.Forms.Integration;

namespace SOTExam.Agent.UI;

internal static class Prompt
{
    public static string? Show(string title, string defaultValue)
    {
        var viewModel = PromptViewModelFactory.Create(title, defaultValue);
        using var form = new PromptDialogForm(viewModel);
        return form.ShowDialog() == DialogResult.OK ? form.Value : null;
    }
}

internal sealed class PromptDialogForm : Form
{
    private readonly PromptView _view;

    public string Value => _view.Value;

    internal PromptDialogForm(PromptViewModel viewModel)
    {
        _view = new PromptView(viewModel);

        Text = viewModel.WindowTitle;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = Theme.Sizes.PromptWindow;
        MinimumSize = Theme.Sizes.PromptWindow;
        BackColor = Theme.Colors.AppBackground;
        Font = Theme.Typography.Body();
        Icon = UiComponents.LoadFormIcon();
        KeyPreview = true;

        var host = new ElementHost
        {
            Dock = DockStyle.Fill,
            Child = _view
        };
        Controls.Add(host);

        _view.ConfirmRequested += OnConfirmRequested;
        _view.CancelRequested += OnCancelRequested;
        KeyDown += OnFormKeyDown;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _view.ConfirmRequested -= OnConfirmRequested;
            _view.CancelRequested -= OnCancelRequested;
            KeyDown -= OnFormKeyDown;
        }

        base.Dispose(disposing);
    }

    private void OnConfirmRequested()
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private void OnCancelRequested()
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            OnConfirmRequested();
            return;
        }

        if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            OnCancelRequested();
        }
    }
}
