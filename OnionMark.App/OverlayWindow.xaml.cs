using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Interop;
using System.Windows.Media;

namespace OnionMark.App;

public partial class OverlayWindow : Window
{
    private readonly Stack<IInkHistoryAction> _undoActions = [];
    private readonly Stack<IInkHistoryAction> _redoActions = [];
    private bool _isPassThrough = true;
    private bool _isOverlayVisible = true;
    private bool _sourceInitialized;
    private bool _isApplyingHistory;

    public OverlayWindow()
    {
        InitializeComponent();
        ConfigureBrush();
        PositionToVirtualDesktop();
    }

    public event EventHandler<OverlayStateChangedEventArgs>? OverlayStateChanged;

    public event EventHandler? HistoryChanged;

    public bool IsPassThrough => _isPassThrough;

    public bool IsOverlayVisible => _isOverlayVisible;

    public bool CanUndo => _undoActions.Count > 0;

    public bool CanRedo => _redoActions.Count > 0;

    public Color CurrentBrushColor => DrawingSurface.DefaultDrawingAttributes.Color;

    public void SetPassThrough(bool value)
    {
        _isPassThrough = value;

        if (_sourceInitialized)
        {
            ApplyWindowStyles();
        }

        ApplyDrawingMode();
        OverlayStateChanged?.Invoke(this, new OverlayStateChangedEventArgs(_isPassThrough, _isOverlayVisible));
    }

    public void ClearMarks()
    {
        if (DrawingSurface.Strokes.Count == 0)
        {
            return;
        }

        var action = new ClearStrokesAction(DrawingSurface.Strokes);
        RecordHistory(action);
        DrawingSurface.Strokes.Clear();
    }

    public void Undo()
    {
        if (!CanUndo)
        {
            return;
        }

        var action = _undoActions.Pop();
        _isApplyingHistory = true;
        action.Undo(DrawingSurface.Strokes);
        _isApplyingHistory = false;

        _redoActions.Push(action);
        HistoryChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Redo()
    {
        if (!CanRedo)
        {
            return;
        }

        var action = _redoActions.Pop();
        _isApplyingHistory = true;
        action.Redo(DrawingSurface.Strokes);
        _isApplyingHistory = false;

        _undoActions.Push(action);
        HistoryChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetBrushColor(Color color)
    {
        var attributes = DrawingSurface.DefaultDrawingAttributes.Clone();
        attributes.Color = color;
        DrawingSurface.DefaultDrawingAttributes = attributes;
    }

    public void SetOverlayVisible(bool value)
    {
        if (_isOverlayVisible == value)
        {
            return;
        }

        _isOverlayVisible = value;
        DrawingSurface.Visibility = _isOverlayVisible ? Visibility.Visible : Visibility.Hidden;
        ApplyDrawingMode();

        OverlayStateChanged?.Invoke(this, new OverlayStateChangedEventArgs(_isPassThrough, _isOverlayVisible));
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        _sourceInitialized = true;
        ApplyWindowStyles();
    }

    protected override void OnClosed(EventArgs e)
    {
        _sourceInitialized = false;
        base.OnClosed(e);
    }

    private void DrawingSurface_StrokeCollected(object sender, InkCanvasStrokeCollectedEventArgs e)
    {
        if (_isApplyingHistory)
        {
            return;
        }

        RecordHistory(new AddStrokeAction(e.Stroke));
    }

    private void RecordHistory(IInkHistoryAction action)
    {
        _undoActions.Push(action);
        _redoActions.Clear();
        HistoryChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ApplyWindowStyles()
    {
        var handle = new WindowInteropHelper(this).Handle;

        if (handle == IntPtr.Zero)
        {
            return;
        }

        Win32WindowStyles.SetExtendedStyle(handle, Win32WindowStyles.WsExLayered, true);
        Win32WindowStyles.SetExtendedStyle(handle, Win32WindowStyles.WsExToolWindow, true);
        Win32WindowStyles.SetExtendedStyle(handle, Win32WindowStyles.WsExNoActivate, true);
        Win32WindowStyles.SetExtendedStyle(handle, Win32WindowStyles.WsExTransparent, _isPassThrough);
    }

    private void ApplyDrawingMode()
    {
        DrawingSurface.EditingMode = _isPassThrough || !_isOverlayVisible
            ? InkCanvasEditingMode.None
            : InkCanvasEditingMode.Ink;
        DrawingSurface.IsHitTestVisible = !_isPassThrough && _isOverlayVisible;
    }

    private void ConfigureBrush()
    {
        DrawingSurface.DefaultDrawingAttributes = new DrawingAttributes
        {
            Color = Color.FromRgb(255, 159, 67),
            Width = 5,
            Height = 5,
            FitToCurve = true,
            IgnorePressure = false,
            StylusTip = StylusTip.Ellipse
        };
    }

    private void PositionToVirtualDesktop()
    {
        Left = SystemParameters.VirtualScreenLeft;
        Top = SystemParameters.VirtualScreenTop;
        Width = SystemParameters.VirtualScreenWidth;
        Height = SystemParameters.VirtualScreenHeight;
    }

    private interface IInkHistoryAction
    {
        void Undo(StrokeCollection strokes);

        void Redo(StrokeCollection strokes);
    }

    private sealed class AddStrokeAction : IInkHistoryAction
    {
        private readonly Stroke _stroke;

        public AddStrokeAction(Stroke stroke)
        {
            _stroke = stroke;
        }

        public void Undo(StrokeCollection strokes)
        {
            if (strokes.Contains(_stroke))
            {
                strokes.Remove(_stroke);
            }
        }

        public void Redo(StrokeCollection strokes)
        {
            if (!strokes.Contains(_stroke))
            {
                strokes.Add(_stroke);
            }
        }
    }

    private sealed class ClearStrokesAction : IInkHistoryAction
    {
        private readonly List<Stroke> _strokes;

        public ClearStrokesAction(StrokeCollection strokes)
        {
            _strokes = [.. strokes];
        }

        public void Undo(StrokeCollection strokes)
        {
            strokes.Clear();
            foreach (var stroke in _strokes)
            {
                strokes.Add(stroke);
            }
        }

        public void Redo(StrokeCollection strokes)
        {
            strokes.Clear();
        }
    }
}
