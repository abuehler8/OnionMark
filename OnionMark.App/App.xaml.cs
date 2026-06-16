using System.Windows;

namespace OnionMark.App;

public partial class App : Application
{
    private OverlayWindow? _overlayWindow;
    private ToolbarWindow? _toolbarWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _overlayWindow = new OverlayWindow();
        _toolbarWindow = new ToolbarWindow(_overlayWindow);

        _overlayWindow.Show();
        _toolbarWindow.Owner = _overlayWindow;
        _toolbarWindow.Show();
        _toolbarWindow.Activate();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _toolbarWindow = null;
        _overlayWindow = null;

        base.OnExit(e);
    }
}
