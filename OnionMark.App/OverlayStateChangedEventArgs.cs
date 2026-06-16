namespace OnionMark.App;

public sealed class OverlayStateChangedEventArgs : EventArgs
{
    public OverlayStateChangedEventArgs(bool isPassThrough, bool isOverlayVisible)
    {
        IsPassThrough = isPassThrough;
        IsOverlayVisible = isOverlayVisible;
    }

    public bool IsPassThrough { get; }

    public bool IsOverlayVisible { get; }
}
