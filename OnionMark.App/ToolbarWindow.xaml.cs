using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Media;

namespace OnionMark.App;

public partial class ToolbarWindow : Window
{
    private static readonly Brush SelectedBackground = new SolidColorBrush(Color.FromRgb(43, 110, 185));
    private static readonly Brush SelectedBorder = new SolidColorBrush(Color.FromRgb(111, 169, 232));
    private static readonly Brush DefaultBackground = new SolidColorBrush(Color.FromRgb(48, 54, 64));
    private static readonly Brush DefaultBorder = new SolidColorBrush(Color.FromRgb(74, 85, 101));
    private static readonly Brush SelectedSwatchBorder = new SolidColorBrush(Color.FromRgb(245, 247, 250));
    private static readonly Brush DefaultSwatchBorder = new SolidColorBrush(Color.FromRgb(21, 26, 32));

    private readonly OverlayWindow _overlayWindow;
    private GlobalHotkeyManager? _hotkeyManager;

    public ToolbarWindow(OverlayWindow overlayWindow)
    {
        _overlayWindow = overlayWindow;
        _overlayWindow.OverlayStateChanged += OverlayWindow_StateChanged;
        _overlayWindow.HistoryChanged += OverlayWindow_HistoryChanged;

        InitializeComponent();
        RefreshState();
        RefreshHistoryState();
        RefreshColorSelection();
    }

    protected override void OnClosed(EventArgs e)
    {
        _hotkeyManager?.Dispose();
        _overlayWindow.HistoryChanged -= OverlayWindow_HistoryChanged;
        _overlayWindow.OverlayStateChanged -= OverlayWindow_StateChanged;
        base.OnClosed(e);
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        var handle = new WindowInteropHelper(this).Handle;
        _hotkeyManager = new GlobalHotkeyManager(handle);
        _hotkeyManager.HotkeyPressed += HotkeyManager_HotkeyPressed;

        _hotkeyManager.Register(GlobalHotkey.PassMode, KeyModifiers.Control | KeyModifiers.Alt, VirtualKey.P);
        _hotkeyManager.Register(GlobalHotkey.BrushMode, KeyModifiers.Control | KeyModifiers.Alt, VirtualKey.B);
        _hotkeyManager.Register(GlobalHotkey.ToggleInk, KeyModifiers.Control | KeyModifiers.Alt, VirtualKey.I);
        _hotkeyManager.Register(GlobalHotkey.ClearInk, KeyModifiers.Control | KeyModifiers.Alt, VirtualKey.C);
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Left = SystemParameters.VirtualScreenLeft + 24;
        Top = SystemParameters.VirtualScreenTop + 24;
        Topmost = true;
    }

    private void PassButton_Click(object sender, RoutedEventArgs e)
    {
        ActivatePassMode();
    }

    private void BrushButton_Click(object sender, RoutedEventArgs e)
    {
        ActivateBrushMode();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        ClearInk();
    }

    private void UndoButton_Click(object sender, RoutedEventArgs e)
    {
        _overlayWindow.Undo();
        BringToolbarToFront();
    }

    private void RedoButton_Click(object sender, RoutedEventArgs e)
    {
        _overlayWindow.Redo();
        BringToolbarToFront();
    }

    private void InkVisibilityButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleInkVisibility();
    }

    private void ColorSwatch_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string colorValue)
        {
            return;
        }

        if (ColorConverter.ConvertFromString(colorValue) is Color color)
        {
            _overlayWindow.SetBrushColor(color);
            RefreshColorSelection();
            BringToolbarToFront();
        }
    }

    private void ExitButton_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void DragHandle_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void OverlayWindow_StateChanged(object? sender, OverlayStateChangedEventArgs e)
    {
        RefreshState();
        BringToolbarToFront();
    }

    private void OverlayWindow_HistoryChanged(object? sender, EventArgs e)
    {
        RefreshHistoryState();
    }

    private void HotkeyManager_HotkeyPressed(object? sender, GlobalHotkeyEventArgs e)
    {
        switch (e.Hotkey)
        {
            case GlobalHotkey.PassMode:
                ActivatePassMode();
                break;
            case GlobalHotkey.BrushMode:
                ActivateBrushMode();
                break;
            case GlobalHotkey.ToggleInk:
                ToggleInkVisibility();
                break;
            case GlobalHotkey.ClearInk:
                ClearInk();
                break;
        }
    }

    private void ActivatePassMode()
    {
        _overlayWindow.SetPassThrough(true);
        BringToolbarToFront();
    }

    private void ActivateBrushMode()
    {
        _overlayWindow.SetOverlayVisible(true);
        _overlayWindow.SetPassThrough(false);
        BringToolbarToFront();
    }

    private void ToggleInkVisibility()
    {
        _overlayWindow.SetOverlayVisible(!_overlayWindow.IsOverlayVisible);
        BringToolbarToFront();
    }

    private void ClearInk()
    {
        _overlayWindow.ClearMarks();
        BringToolbarToFront();
    }

    private void RefreshState()
    {
        SetButtonSelected(PassButton, _overlayWindow.IsPassThrough);
        SetButtonSelected(BrushButton, !_overlayWindow.IsPassThrough);

        InkVisibilityTitle.Text = _overlayWindow.IsOverlayVisible ? "Ink ON" : "Ink OFF";
        SetButtonSelected(InkVisibilityButton, _overlayWindow.IsOverlayVisible);
    }

    private void RefreshHistoryState()
    {
        UndoButton.IsEnabled = _overlayWindow.CanUndo;
        RedoButton.IsEnabled = _overlayWindow.CanRedo;
    }

    private void RefreshColorSelection()
    {
        foreach (var swatch in GetColorSwatches())
        {
            var isSelected = swatch.Tag is string colorValue
                && ColorConverter.ConvertFromString(colorValue) is Color color
                && color == _overlayWindow.CurrentBrushColor;

            swatch.BorderBrush = isSelected ? SelectedSwatchBorder : DefaultSwatchBorder;
        }
    }

    private void BringToolbarToFront()
    {
        var handle = new WindowInteropHelper(this).Handle;

        if (handle != IntPtr.Zero)
        {
            Win32WindowStyles.SetTopmost(handle);
        }
    }

    private static void SetButtonSelected(
        Button button,
        bool isSelected)
    {
        button.Background = isSelected ? SelectedBackground : DefaultBackground;
        button.BorderBrush = isSelected ? SelectedBorder : DefaultBorder;
    }

    private IEnumerable<Button> GetColorSwatches()
    {
        yield return YellowSwatch;
        yield return OrangeSwatch;
        yield return TealSwatch;
        yield return PurpleSwatch;
        yield return RedSwatch;
        yield return BlueSwatch;
        yield return GreenSwatch;
        yield return WhiteSwatch;
        yield return BlackSwatch;
    }
}
