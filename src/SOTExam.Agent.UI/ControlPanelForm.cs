using System.Diagnostics;
using System.IO;
using System.Windows.Forms.Integration;

namespace SOTExam.Agent.UI;

internal sealed class ControlPanelForm : Form
{
    private readonly DashboardView _view;

    public event Func<Task>? RefreshRequested;
    public event Func<Task>? StartServiceRequested;
    public event Func<Task>? StopServiceRequested;
    public event Action? ExitRequested;

    public bool AllowClose { get; set; }

    public ControlPanelForm()
    {
        Text = UiCopy.App.Name;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(920, 700);
        ClientSize = Theme.Sizes.DashboardWindow;
        BackColor = Theme.Colors.AppBackground;
        Font = Theme.Typography.Body();
        Icon = UiComponents.LoadFormIcon();
        AutoScaleMode = AutoScaleMode.Dpi;
        KeyPreview = true;

        _view = new DashboardView();
        _view.RefreshRequested += async () => await InvokeActionAsync(RefreshRequested);
        _view.StartServiceRequested += async () => await InvokeActionAsync(StartServiceRequested);
        _view.StopServiceRequested += async () => await InvokeActionAsync(StopServiceRequested);
        _view.OpenLogsRequested += OpenLogsFolder;
        _view.HideRequested += () => Hide();
        _view.ExitRequested += RequestExit;

        var host = new ElementHost
        {
            Dock = DockStyle.Fill,
            Child = _view
        };
        Controls.Add(host);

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

    public void UpdateState(string status, string? activeSessionId)
    {
        var viewModel = DashboardViewModelFactory.Create(status, activeSessionId);
        _view.Apply(viewModel);
    }

    public void EnsureForeground()
    {
        if (!Visible)
        {
            Show();
        }

        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }

        Activate();
        BringToFront();
        TopMost = true;
        TopMost = false;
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
}
