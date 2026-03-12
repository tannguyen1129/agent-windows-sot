using System.Drawing;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;

namespace SOTExam.Agent.UI;

internal sealed class TrayApplicationContext : ApplicationContext
{
    private const string AppName = "SOTGuard";
    private readonly ControlPanelForm _dashboard;
    private readonly NotifyIcon _notifyIcon;
    private readonly HttpClient _httpClient;
    private readonly HotkeyBlocker _hotkeyBlocker;
    private readonly System.Windows.Forms.Timer _healthTimer;
    private string _status = UiCopy.Tray.Initializing;
    private string? _activeSessionId;
    private bool _exitScheduled;

    public TrayApplicationContext()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://127.0.0.1:17777")
        };
        _hotkeyBlocker = new HotkeyBlocker();
        _dashboard = new ControlPanelForm();
        _dashboard.RefreshRequested += () => RefreshStatusAsync(showBalloon: true);
        _dashboard.StartServiceRequested += StartLocalServiceAsync;
        _dashboard.StopServiceRequested += StopLocalServiceAsync;
        _dashboard.ExitRequested += ExitThread;

        var menu = CreateTrayMenu();
        menu.Items.Add(UiCopy.Tray.OpenDashboard, null, (_, _) => ShowDashboard());
        menu.Items.Add(UiCopy.Actions.RefreshStatus, null, async (_, _) => await RefreshStatusAsync(showBalloon: true));
        var supportMenu = new ToolStripMenuItem(UiCopy.Tray.SupportTools);
        supportMenu.DropDownItems.Add(UiCopy.Tray.RunManualHandshake, null, async (_, _) => await RunHandshakeAsync());
        supportMenu.DropDownItems.Add(UiCopy.Tray.FinishActiveSession, null, async (_, _) => await FinishSessionAsync());
        menu.Items.Add(supportMenu);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(UiCopy.Tray.ExitApp, null, (_, _) => ExitThread());

        _notifyIcon = new NotifyIcon
        {
            Text = $"{AppName} | {UiCopy.Tray.LocalMonitor}",
            Icon = LoadTrayIcon(),
            ContextMenuStrip = menu,
            Visible = true
        };
        _notifyIcon.DoubleClick += (_, _) => ShowDashboard();

        _healthTimer = new System.Windows.Forms.Timer
        {
            Interval = 5000
        };
        _healthTimer.Tick += async (_, _) => await RefreshStatusAsync();
        _healthTimer.Start();

        _ = RefreshStatusAsync(showBalloon: true);
        ShowDashboard();
    }

    protected override void ExitThreadCore()
    {
        _healthTimer.Stop();
        _dashboard.AllowClose = true;
        _dashboard.Close();
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _httpClient.Dispose();
        _hotkeyBlocker.Dispose();
        base.ExitThreadCore();
    }

    private void ShowDashboard()
    {
        if (_dashboard.Visible)
        {
            _dashboard.Activate();
            _dashboard.BringToFront();
            return;
        }

        _dashboard.Show();
        _dashboard.Activate();
    }

    private async Task RefreshStatusAsync(bool showBalloon = false)
    {
        try
        {
            var health = await _httpClient.GetFromJsonAsync<HealthResponse>("/health");
            if (health?.ok == true)
            {
                _status = UiCopy.Tray.LocalServiceOnline;
                _activeSessionId = health.activeSessionId;
                await ApplyRuntimeLockdownAsync();
            }
            else
            {
                _status = UiCopy.Tray.LocalServiceWarning;
                _activeSessionId = null;
                DisableHotkeyBlocker();
            }
        }
        catch
        {
            _status = UiCopy.Tray.LocalServiceOffline;
            _activeSessionId = null;
            DisableHotkeyBlocker();
        }

        _notifyIcon.Text = BuildTooltip();
        _dashboard.UpdateState(_status, _activeSessionId);
        if (showBalloon)
        {
            _notifyIcon.ShowBalloonTip(
                timeout: 1500,
                tipTitle: AppName,
                tipText: _status,
                tipIcon: ResolveBalloonIcon(_status));
        }
    }

    private async Task RunHandshakeAsync()
    {
        using var dialog = new HandshakeForm();
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var payload = new
        {
            joinIntentToken = dialog.JoinIntentToken,
            deviceId = dialog.DeviceId,
            backendBaseUrl = dialog.BackendBaseUrl
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/v1/handshake", payload);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show(
                    $"{UiCopy.Tray.HandshakeFailed}\n\nStatus: {(int)response.StatusCode}\n{body}",
                    UiCopy.Tray.ManualHandshakeTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            using var json = JsonDocument.Parse(body);
            _activeSessionId = json.RootElement.GetProperty("backendSession").GetProperty("examSessionId").GetString();
            _status = UiCopy.Tray.ManualHandshakeCompleted;
            _notifyIcon.ShowBalloonTip(2000, AppName, UiCopy.Tray.ManualHandshakeCompletedMessage, ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"{UiCopy.Tray.HandshakeRequestError}\n\n{ex.Message}",
                UiCopy.Tray.ManualHandshakeTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _notifyIcon.Text = BuildTooltip();
        }
    }

    private async Task FinishSessionAsync()
    {
        var examId = Prompt.Show("Exam ID", "exam-001");
        if (string.IsNullOrWhiteSpace(examId))
        {
            return;
        }

        var payload = new
        {
            examId,
            examSessionId = _activeSessionId,
            reason = "tray-ui-finish"
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/v1/finish", payload);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show(
                    $"{UiCopy.Tray.FinishFailed}\n\nStatus: {(int)response.StatusCode}\n{body}",
                    UiCopy.Tray.FinishSessionTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _activeSessionId = null;
            _status = UiCopy.Tray.SessionFinished;
            _notifyIcon.ShowBalloonTip(1500, AppName, UiCopy.Tray.SessionClosed, ToolTipIcon.Info);
            ScheduleExit();
        }
        catch (Exception ex) when (IsBridgeUnavailable(ex))
        {
            _activeSessionId = null;
            _status = UiCopy.Tray.SessionFinished;
            _notifyIcon.ShowBalloonTip(1500, AppName, UiCopy.Tray.SessionEndedAndClosing, ToolTipIcon.Info);
            ScheduleExit();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"{UiCopy.Tray.FinishRequestError}\n\n{ex.Message}",
                UiCopy.Tray.FinishSessionTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _notifyIcon.Text = BuildTooltip();
        }
    }

    private async Task StartLocalServiceAsync()
    {
        try
        {
            var queryBeforeStart = RunProcessCapture("sc.exe", "query SOTExamAgentService");
            if (queryBeforeStart.Contains("FAILED 1060", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    UiCopy.Tray.StartServiceMissing,
                    UiCopy.Tray.StartServiceTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (queryBeforeStart.Contains("RUNNING", StringComparison.OrdinalIgnoreCase))
            {
                _notifyIcon.ShowBalloonTip(1500, AppName, UiCopy.Tray.StartServiceStarted, ToolTipIcon.Info);
                return;
            }

            var startOutput = RunProcessCapture("sc.exe", "start SOTExamAgentService");
            if (startOutput.Contains("FAILED 5", StringComparison.OrdinalIgnoreCase))
            {
                if (!TryRunServiceCommandElevated("start"))
                {
                    MessageBox.Show(
                        UiCopy.Tray.StartServiceUacDeclined,
                        UiCopy.Tray.StartServiceTitle,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (startOutput.Contains("FAILED 1060", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    UiCopy.Tray.StartServiceMissing,
                    UiCopy.Tray.StartServiceTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            else if (!startOutput.Contains("START_PENDING", StringComparison.OrdinalIgnoreCase) &&
                     !startOutput.Contains("RUNNING", StringComparison.OrdinalIgnoreCase) &&
                     !startOutput.Contains("FAILED 1056", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(startOutput);
            }

            _notifyIcon.ShowBalloonTip(1500, AppName, UiCopy.Tray.StartServiceStarted, ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"{UiCopy.Tray.StartServiceFailed}\n\n{ex.Message}",
                UiCopy.Tray.StartServiceTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            await RefreshStatusAsync(showBalloon: true);
            FocusDashboard();
        }
    }

    private async Task StopLocalServiceAsync()
    {
        try
        {
            var queryBeforeStop = RunProcessCapture("sc.exe", "query SOTExamAgentService");
            if (queryBeforeStop.Contains("FAILED 1060", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    UiCopy.Tray.StopServiceMissing,
                    UiCopy.Tray.StopServiceTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (queryBeforeStop.Contains("STOPPED", StringComparison.OrdinalIgnoreCase))
            {
                _notifyIcon.ShowBalloonTip(1500, AppName, UiCopy.Tray.StopServiceStopped, ToolTipIcon.Info);
                return;
            }

            var stopOutput = RunProcessCapture("sc.exe", "stop SOTExamAgentService");
            if (stopOutput.Contains("FAILED 5", StringComparison.OrdinalIgnoreCase))
            {
                if (!TryRunServiceCommandElevated("stop"))
                {
                    MessageBox.Show(
                        UiCopy.Tray.StopServiceUacDeclined,
                        UiCopy.Tray.StopServiceTitle,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (stopOutput.Contains("FAILED 1060", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    UiCopy.Tray.StopServiceMissing,
                    UiCopy.Tray.StopServiceTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            else if (!stopOutput.Contains("STOP_PENDING", StringComparison.OrdinalIgnoreCase) &&
                     !stopOutput.Contains("STOPPED", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(stopOutput);
            }

            _notifyIcon.ShowBalloonTip(1500, AppName, UiCopy.Tray.StopServiceStopped, ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"{UiCopy.Tray.StopServiceFailed}\n\n{ex.Message}",
                UiCopy.Tray.StopServiceTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            await RefreshStatusAsync(showBalloon: true);
            FocusDashboard();
        }
    }

    private static bool TryRunServiceCommandElevated(string command)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "sc.exe",
                Arguments = $"{command} SOTExamAgentService",
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            });

            if (process is null)
            {
                return false;
            }

            process.WaitForExit(15000);
            return process.ExitCode == 0;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            return false;
        }
    }

    private static string RunProcessCapture(string fileName, string arguments)
    {
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            }
        };

        process.Start();
        var stdOut = process.StandardOutput.ReadToEnd();
        var stdErr = process.StandardError.ReadToEnd();
        process.WaitForExit(15000);

        return string.Concat(stdOut, Environment.NewLine, stdErr).Trim();
    }

    private void FocusDashboard()
    {
        if (_dashboard.IsDisposed)
        {
            return;
        }

        _dashboard.EnsureForeground();
    }

    private string BuildTooltip()
    {
        var session = string.IsNullOrWhiteSpace(_activeSessionId) ? UiCopy.Tray.SessionIdle : $"Session: {_activeSessionId}";
        var tooltip = $"{AppName} | {_status} | {session}";
        return tooltip.Length > 63 ? tooltip[..63] : tooltip;
    }

    private async Task ApplyRuntimeLockdownAsync()
    {
        try
        {
            var state = await _httpClient.GetFromJsonAsync<RuntimeStateResponse>("/api/v1/runtime-state");
            if (state is null)
            {
                DisableHotkeyBlocker();
                return;
            }

            if (state.Active && state.DisableHotkeys)
            {
                if (!_hotkeyBlocker.Enabled)
                {
                    _hotkeyBlocker.Enable();
                    _notifyIcon.ShowBalloonTip(1000, AppName, UiCopy.Tray.KeyboardLockdownActive, ToolTipIcon.Warning);
                }
            }
            else
            {
                DisableHotkeyBlocker();
            }
        }
        catch
        {
            DisableHotkeyBlocker();
        }
    }

    private void DisableHotkeyBlocker()
    {
        if (_hotkeyBlocker.Enabled)
        {
            _hotkeyBlocker.Disable();
        }
    }

    private void ScheduleExit()
    {
        if (_exitScheduled)
        {
            return;
        }

        _exitScheduled = true;
        var exitTimer = new System.Windows.Forms.Timer
        {
            Interval = 1200
        };
        exitTimer.Tick += (_, _) =>
        {
            exitTimer.Stop();
            exitTimer.Dispose();
            ExitThread();
        };
        exitTimer.Start();
    }

    private static ContextMenuStrip CreateTrayMenu()
    {
        return new ContextMenuStrip
        {
            BackColor = Theme.Colors.Surface,
            ForeColor = Theme.Colors.TextPrimary,
            Font = Theme.Typography.Body(9.5F),
            ShowImageMargin = false,
            Renderer = new ToolStripProfessionalRenderer(new EnterpriseColorTable())
        };
    }

    private static ToolTipIcon ResolveBalloonIcon(string status)
    {
        if (status.Contains("offline", StringComparison.OrdinalIgnoreCase))
        {
            return ToolTipIcon.Warning;
        }

        if (status.Contains("warning", StringComparison.OrdinalIgnoreCase))
        {
            return ToolTipIcon.Warning;
        }

        return ToolTipIcon.Info;
    }

    private static bool IsBridgeUnavailable(Exception ex)
    {
        if (ex is HttpRequestException httpRequestException &&
            httpRequestException.InnerException is SocketException socketException &&
            socketException.SocketErrorCode == SocketError.ConnectionRefused)
        {
            return true;
        }

        return ex.Message.Contains("actively refused", StringComparison.OrdinalIgnoreCase);
    }

    private static Icon LoadTrayIcon()
    {
        var iconPath = Path.Combine(AppContext.BaseDirectory, "SOTGuard.ico");
        if (File.Exists(iconPath))
        {
            return new Icon(iconPath);
        }

        return Theme.Icons.FallbackTrayIcon;
    }

    private sealed record HealthResponse(bool ok, string? activeSessionId);
    private sealed record RuntimeStateResponse(
        bool Active,
        string? ExamSessionId,
        string PolicyVersion,
        bool DisableHotkeys,
        bool DisableClipboard,
        bool EnforceAllowedProcesses,
        DateTimeOffset ServerTimeUtc);
}

internal sealed class EnterpriseColorTable : ProfessionalColorTable
{
    public override Color MenuItemSelected => Theme.Colors.MenuSelected;
    public override Color MenuItemBorder => Theme.Colors.MenuSelectedBorder;
    public override Color MenuBorder => Theme.Colors.Border;
    public override Color ToolStripDropDownBackground => Theme.Colors.Surface;
    public override Color ImageMarginGradientBegin => Theme.Colors.Surface;
    public override Color ImageMarginGradientMiddle => Theme.Colors.Surface;
    public override Color ImageMarginGradientEnd => Theme.Colors.Surface;
}
