using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SOTExam.Agent.UI;

internal sealed class HotkeyBlocker : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WmKeyDown = 0x0100;
    private const int WmSysKeyDown = 0x0104;
    private const int VkTab = 0x09;
    private const int VkEscape = 0x1B;
    private const int VkLwin = 0x5B;
    private const int VkRwin = 0x5C;
    private const int VkSnapshot = 0x2C;
    private const int VkControl = 0x11;
    private const int VkMenu = 0x12; // Alt

    private IntPtr _hookHandle = IntPtr.Zero;
    private HookProc? _hookProc;
    private bool _enabled;

    public bool Enabled => _enabled;

    public void Enable()
    {
        if (_enabled)
        {
            return;
        }

        _hookProc = HookCallback;
        using var current = Process.GetCurrentProcess();
        using var module = current.MainModule;
        var moduleHandle = GetModuleHandle(module?.ModuleName);
        _hookHandle = SetWindowsHookEx(WhKeyboardLl, _hookProc, moduleHandle, 0);
        if (_hookHandle == IntPtr.Zero)
        {
            throw new InvalidOperationException("Failed to install keyboard hook.");
        }

        _enabled = true;
    }

    public void Disable()
    {
        if (!_enabled)
        {
            return;
        }

        if (_hookHandle != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_hookHandle);
            _hookHandle = IntPtr.Zero;
        }

        _enabled = false;
    }

    public void Dispose()
    {
        Disable();
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && (wParam == (IntPtr)WmKeyDown || wParam == (IntPtr)WmSysKeyDown))
        {
            var vkCode = Marshal.ReadInt32(lParam);
            var altDown = (GetAsyncKeyState(VkMenu) & 0x8000) != 0;
            var ctrlDown = (GetAsyncKeyState(VkControl) & 0x8000) != 0;

            if ((altDown && vkCode == VkTab) ||
                (ctrlDown && vkCode == VkEscape) ||
                vkCode == VkLwin ||
                vkCode == VkRwin ||
                vkCode == VkSnapshot)
            {
                return (IntPtr)1;
            }
        }

        return CallNextHookEx(_hookHandle, nCode, wParam, lParam);
    }

    private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hmod, uint dwThreadId);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
}
