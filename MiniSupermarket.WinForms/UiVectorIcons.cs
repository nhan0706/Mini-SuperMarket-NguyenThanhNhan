#nullable enable
using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

internal enum UiIconKind
{
    Leaf,
    PosCart,
    CategoryGrid,
    ProductBox,
    Customers,
    ReportChart,
    UserShield,
    LogOut,
    BackArrow,
    Search,
    CheckCircle,
    AlertTriangle,
    Receipt,
    RevenueCoin,
    Trophy
}

/// <summary>
/// Anti-aliased Lucide-inspired vector icons drawn via GDI+ paths (zero emojis, consistent 1.75px stroke).
/// </summary>
internal static class UiVectorIcons
{
    internal static Bitmap Create(UiIconKind kind, Color color, int size = 18)
    {
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent);

        float s = size / 24f;
        using var pen = new Pen(color, Math.Max(1.6f, 1.85f * s))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using var brush = new SolidBrush(color);

        switch (kind)
        {
            case UiIconKind.Leaf:
                using (var path = new GraphicsPath())
                {
                    path.AddBezier(5 * s, 19 * s, 5 * s, 9 * s, 12 * s, 4 * s, 20 * s, 4 * s);
                    path.AddBezier(20 * s, 4 * s, 20 * s, 12 * s, 15 * s, 19 * s, 5 * s, 19 * s);
                    g.DrawPath(pen, path);
                }
                g.DrawLine(pen, 5 * s, 19 * s, 14 * s, 10 * s);
                break;

            case UiIconKind.PosCart:
                g.DrawLines(pen, new[]
                {
                    new PointF(3 * s, 4 * s),
                    new PointF(6 * s, 4 * s),
                    new PointF(8.5f * s, 15 * s),
                    new PointF(18.5f * s, 15 * s),
                    new PointF(21 * s, 7 * s),
                    new PointF(6.8f * s, 7 * s)
                });
                g.FillEllipse(brush, 8 * s, 18 * s, 3 * s, 3 * s);
                g.FillEllipse(brush, 16 * s, 18 * s, 3 * s, 3 * s);
                break;

            case UiIconKind.CategoryGrid:
                g.DrawRectangle(pen, 4 * s, 4 * s, 6.5f * s, 6.5f * s);
                g.DrawRectangle(pen, 13.5f * s, 4 * s, 6.5f * s, 6.5f * s);
                g.DrawRectangle(pen, 4 * s, 13.5f * s, 6.5f * s, 6.5f * s);
                g.DrawRectangle(pen, 13.5f * s, 13.5f * s, 6.5f * s, 6.5f * s);
                break;

            case UiIconKind.ProductBox:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(12 * s, 3 * s),
                    new PointF(20 * s, 7.5f * s),
                    new PointF(20 * s, 16.5f * s),
                    new PointF(12 * s, 21 * s),
                    new PointF(4 * s, 16.5f * s),
                    new PointF(4 * s, 7.5f * s)
                });
                g.DrawLine(pen, 4 * s, 7.5f * s, 12 * s, 12 * s);
                g.DrawLine(pen, 20 * s, 7.5f * s, 12 * s, 12 * s);
                g.DrawLine(pen, 12 * s, 12 * s, 12 * s, 21 * s);
                break;

            case UiIconKind.Customers:
                g.DrawEllipse(pen, 6 * s, 4 * s, 6 * s, 6 * s);
                g.DrawArc(pen, 3 * s, 13 * s, 12 * s, 9 * s, 180, 180);
                g.DrawArc(pen, 13 * s, 5 * s, 5 * s, 5 * s, -60, 150);
                g.DrawArc(pen, 14 * s, 13.5f * s, 7 * s, 7 * s, 220, 110);
                break;

            case UiIconKind.ReportChart:
                g.DrawLine(pen, 4 * s, 20 * s, 20 * s, 20 * s);
                g.DrawLine(pen, 7 * s, 20 * s, 7 * s, 13 * s);
                g.DrawLine(pen, 12 * s, 20 * s, 12 * s, 8 * s);
                g.DrawLine(pen, 17 * s, 20 * s, 17 * s, 5 * s);
                break;

            case UiIconKind.UserShield:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(12 * s, 3 * s),
                    new PointF(19 * s, 6 * s),
                    new PointF(19 * s, 12 * s),
                    new PointF(12 * s, 21 * s),
                    new PointF(5 * s, 12 * s),
                    new PointF(5 * s, 6 * s)
                });
                g.DrawLines(pen, new[]
                {
                    new PointF(9 * s, 12 * s),
                    new PointF(11.2f * s, 14.2f * s),
                    new PointF(15.5f * s, 9.8f * s)
                });
                break;

            case UiIconKind.LogOut:
                g.DrawLines(pen, new[]
                {
                    new PointF(10 * s, 4 * s),
                    new PointF(5 * s, 4 * s),
                    new PointF(5 * s, 20 * s),
                    new PointF(10 * s, 20 * s)
                });
                g.DrawLine(pen, 10 * s, 12 * s, 20 * s, 12 * s);
                g.DrawLines(pen, new[]
                {
                    new PointF(16 * s, 8 * s),
                    new PointF(20 * s, 12 * s),
                    new PointF(16 * s, 16 * s)
                });
                break;

            case UiIconKind.BackArrow:
                g.DrawLine(pen, 19 * s, 12 * s, 5 * s, 12 * s);
                g.DrawLines(pen, new[]
                {
                    new PointF(11 * s, 6 * s),
                    new PointF(5 * s, 12 * s),
                    new PointF(11 * s, 18 * s)
                });
                break;

            case UiIconKind.Search:
                g.DrawEllipse(pen, 4 * s, 4 * s, 12 * s, 12 * s);
                g.DrawLine(pen, 14.5f * s, 14.5f * s, 20 * s, 20 * s);
                break;

            case UiIconKind.CheckCircle:
                g.DrawEllipse(pen, 3 * s, 3 * s, 18 * s, 18 * s);
                g.DrawLines(pen, new[]
                {
                    new PointF(8 * s, 12 * s),
                    new PointF(11 * s, 15 * s),
                    new PointF(16.5f * s, 9.5f * s)
                });
                break;

            case UiIconKind.AlertTriangle:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(12 * s, 3.5f * s),
                    new PointF(21 * s, 19.5f * s),
                    new PointF(3 * s, 19.5f * s)
                });
                g.DrawLine(pen, 12 * s, 9.5f * s, 12 * s, 14 * s);
                g.FillEllipse(brush, 11 * s, 16 * s, 2 * s, 2 * s);
                break;

            case UiIconKind.Receipt:
                g.DrawRectangle(pen, 5 * s, 3.5f * s, 14 * s, 17 * s);
                g.DrawLine(pen, 8.5f * s, 8.5f * s, 15.5f * s, 8.5f * s);
                g.DrawLine(pen, 8.5f * s, 12.5f * s, 15.5f * s, 12.5f * s);
                g.DrawLine(pen, 8.5f * s, 16.5f * s, 13 * s, 16.5f * s);
                break;

            case UiIconKind.RevenueCoin:
                g.DrawEllipse(pen, 3.5f * s, 3.5f * s, 17 * s, 17 * s);
                g.DrawLine(pen, 12 * s, 7 * s, 12 * s, 17 * s);
                g.DrawArc(pen, 9 * s, 8.5f * s, 6 * s, 3.5f * s, 110, 220);
                g.DrawArc(pen, 9 * s, 12 * s, 6 * s, 3.5f * s, -70, 220);
                break;

            case UiIconKind.Trophy:
                g.DrawLine(pen, 7 * s, 4 * s, 17 * s, 4 * s);
                g.DrawArc(pen, 7 * s, 4 * s, 10 * s, 11 * s, 0, 180);
                g.DrawLine(pen, 12 * s, 15 * s, 12 * s, 19 * s);
                g.DrawLine(pen, 8 * s, 19.5f * s, 16 * s, 19.5f * s);
                g.DrawArc(pen, 4 * s, 5 * s, 4 * s, 6 * s, 90, 180);
                g.DrawArc(pen, 16 * s, 5 * s, 4 * s, 6 * s, -90, 180);
                break;
        }

        return bmp;
    }
}
