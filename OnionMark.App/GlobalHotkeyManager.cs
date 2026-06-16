using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace OnionMark.App;

internal sealed class GlobalHotkeyManager : IDisposable
{
    private const int WmHotkey = 0x0312;

    private readonly IntPtr _windowHandle;
    private readonly HwndSource? _source;
    private readonly HashSet<int> _registeredIds = [];
    private bool _disposed;

    public GlobalHotkeyManager(IntPtr windowHandle)
    {
        _windowHandle = windowHandle;
        _source = HwndSource.FromHwnd(windowHandle);
        _source?.AddHook(WndProc);
    }

    public event EventHandler<GlobalHotkeyEventArgs>? HotkeyPressed;

    public void Register(GlobalHotkey hotkey, KeyModifiers modifiers, VirtualKey key)
    {
        var id = (int)hotkey;

        if (RegisterHotKey(_windowHandle, id, (uint)modifiers, (uint)key))
        {
            _registeredIds.Add(id);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        foreach (var id in _registeredIds)
        {
            UnregisterHotKey(_windowHandle, id);
        }

        _registeredIds.Clear();
        _source?.RemoveHook(WndProc);
        _disposed = true;
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey)
        {
            var hotkey = (GlobalHotkey)wParam.ToInt32();
            HotkeyPressed?.Invoke(this, new GlobalHotkeyEventArgs(hotkey));
            handled = true;
        }

        return IntPtr.Zero;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}

internal sealed class GlobalHotkeyEventArgs : EventArgs
{
    public GlobalHotkeyEventArgs(GlobalHotkey hotkey)
    {
        Hotkey = hotkey;
    }

    public GlobalHotkey Hotkey { get; }
}

internal enum GlobalHotkey
{
    PassMode = 1,
    BrushMode = 2,
    ToggleInk = 3,
    ClearInk = 4
}

[Flags]
internal enum KeyModifiers : uint
{
    Alt = 0x0001,
    Control = 0x0002
}

internal enum VirtualKey : uint
{
    B = 0x42,
    C = 0x43,
    I = 0x49,
    P = 0x50
}
