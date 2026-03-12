using System.Windows.Forms.Integration;

namespace SOTExam.Agent.UI;

internal sealed class HandshakeForm : Form
{
    private readonly HandshakeView _view;

    public string JoinIntentToken => _view.JoinIntentToken;
    public string DeviceId => _view.DeviceId;
    public string BackendBaseUrl => _view.BackendBaseUrl;

    public HandshakeForm()
    {
        var viewModel = HandshakeFormViewModelFactory.Create();
        _view = new HandshakeView(viewModel);

        Text = viewModel.WindowTitle;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = Theme.Sizes.HandshakeWindow;
        MinimumSize = Theme.Sizes.HandshakeWindow;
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
