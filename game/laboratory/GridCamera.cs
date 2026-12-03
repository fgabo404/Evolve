// Converts between grid presentation coordinates and framebuffer pixels using one uniform scale.
// Keeps a bounded cylindrical X origin, cursor-anchored zoom and unchanged open-Y navigation across resizing.
namespace Evolve.Game;

internal sealed class GridCamera
{
    private LaboratoryBounds bounds;
    private bool fitted = true;
    public LaboratoryBounds Viewport { get; private set; }
    public double CenterX { get; private set; }
    public double CenterY { get; private set; }
    public double Scale { get; private set; } = 1;
    public double HorizontalPeriod { get; private set; }

    // The engine period is independent of the polygon bounding box; zero supports an unset/nonperiodic view.
    public void SetBounds(LaboratoryBounds value, double horizontalPeriod = 0)
    {
        if (!double.IsFinite(horizontalPeriod) || horizontalPeriod < 0)
            throw new ArgumentOutOfRangeException(nameof(horizontalPeriod));
        bounds = value; HorizontalPeriod = horizontalPeriod; Fit();
    }
    public void SetViewport(LaboratoryBounds value)
    {
        if (Viewport == value) return;
        Viewport = value;
        if (fitted) Fit();
    }

    public void Fit()
    {
        CenterX = NormalizeX(bounds.X + bounds.Width / 2);
        CenterY = bounds.Y + bounds.Height / 2;
        if (bounds.Width > 0 && bounds.Height > 0 && Viewport.Width > 0 && Viewport.Height > 0)
            Scale = 0.95 * Math.Min(Viewport.Width / bounds.Width, Viewport.Height / bounds.Height);
        fitted = true;
    }

    public (double X, double Y) ToScreen(double x, double y) =>
        (Viewport.X + Viewport.Width / 2 + (x - CenterX) * Scale,
         Viewport.Y + Viewport.Height / 2 + (y - CenterY) * Scale);
    public (double X, double Y) ToWorld(double x, double y) =>
        ((x - Viewport.X - Viewport.Width / 2) / Scale + CenterX,
         (y - Viewport.Y - Viewport.Height / 2) / Scale + CenterY);

    public void Pan(double dx, double dy)
    {
        // Reduce in screen units before division/addition, retaining precision even for very large drags.
        double horizontal = HorizontalPeriod > 0 ? dx % (HorizontalPeriod * Scale) : dx;
        CenterX = NormalizeX(CenterX - horizontal / Scale);
        CenterY -= dy / Scale;
        fitted = false;
    }

    public void Zoom(double wheel, double x, double y)
    {
        var before = ToWorld(x, y);
        Scale = Math.Clamp(Scale * Math.Pow(1.2, Math.Clamp(wheel, -10, 10)), 0.01, 500);
        var after = ToWorld(x, y);
        CenterX = NormalizeX(CenterX + before.X - after.X);
        CenterY += before.Y - after.Y;
        fitted = false;
    }

    // Include every translated footprint intersecting the viewport, including protruding arrows/hex corners.
    // The value tuple needs no array/cache per turn; rendering instances share the same underlying buffers.
    public (int First, int Count) VisibleCopies(double minimumX, double maximumX)
    {
        if (Viewport.Width <= 0 || Viewport.Height <= 0) return (0, 0);
        if (HorizontalPeriod == 0) return (0, 1);
        double left = ToWorld(Viewport.X, Viewport.Y).X;
        double right = ToWorld(Viewport.X + Viewport.Width, Viewport.Y).X;
        int first = checked((int)Math.Ceiling((left - maximumX) / HorizontalPeriod));
        int last = checked((int)Math.Floor((right - minimumX) / HorizontalPeriod));
        return (first, Math.Max(0, checked(last - first + 1)));
    }

    private double NormalizeX(double x) => HorizontalPeriod > 0
        ? GridVisualGeometry.NormalizeX(x, HorizontalPeriod) : x;
}
