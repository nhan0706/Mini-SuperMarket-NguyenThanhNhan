#nullable enable
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

/// <summary>
/// Elevated rounded surface container with anti-aliased 1px organic border and zero flicker.
/// </summary>
internal class RoundedCard : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = UiTheme.RadiusCard;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FillColor { get; set; } = UiTheme.Surface;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = UiTheme.Border;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int BorderThickness { get; set; } = 1;

    public RoundedCard()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Padding = new Padding(UiTheme.SpaceLg);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = UiTheme.RoundedRectPath(rect, CornerRadius);
        using var fill = new SolidBrush(FillColor);
        e.Graphics.FillPath(fill, path);

        if (BorderThickness > 0)
        {
            using var pen = new Pen(BorderColor, BorderThickness);
            e.Graphics.DrawPath(pen, path);
        }
    }
}

/// <summary>
/// Sidebar navigation button with custom vector icon, emerald active left pill, and stable hover states.
/// Inherits Button so FormMainShell's Sidebar traversal and accessibility semantics stay native.
/// </summary>
internal sealed class SidebarNavButton : Button
{
    private bool _isActive;
    private bool _isHovered;
    private Bitmap? _iconDefault;
    private Bitmap? _iconActive;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value) return;
            _isActive = value;
            BackColor = value ? UiTheme.SidebarActiveBg : UiTheme.SidebarBg;
            ForeColor = value ? Color.White : UiTheme.SidebarText;
            Invalidate();
        }
    }

    public SidebarNavButton(UiIconKind iconKind)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = UiTheme.SidebarBg;
        ForeColor = UiTheme.SidebarText;
        Font = UiTheme.FontBody(10F, FontStyle.Regular);
        Height = 46;
        Dock = DockStyle.Top;
        Cursor = Cursors.Hand;
        TextAlign = ContentAlignment.MiddleLeft;
        _iconDefault = UiVectorIcons.Create(iconKind, UiTheme.SidebarMuted, 18);
        _iconActive = UiVectorIcons.Create(iconKind, Color.FromArgb(52, 211, 153), 18);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _isHovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _isHovered = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(UiTheme.SidebarBg);

        var pillRect = new Rectangle(10, 3, Width - 20, Height - 6);
        Color bg = _isActive
            ? UiTheme.SidebarActiveBg
            : (_isHovered ? UiTheme.SidebarHover : UiTheme.SidebarBg);

        if (bg != UiTheme.SidebarBg)
        {
            using var path = UiTheme.RoundedRectPath(pillRect, 8);
            using var brush = new SolidBrush(bg);
            g.FillPath(brush, path);
        }

        // Active left indicator pill
        if (_isActive)
        {
            var barRect = new Rectangle(10, 10, 4, Height - 20);
            using var barPath = UiTheme.RoundedRectPath(barRect, 2);
            using var barBrush = new SolidBrush(Color.FromArgb(52, 211, 153));
            g.FillPath(barBrush, barPath);
        }

        // Vector icon
        var icon = _isActive ? _iconActive : _iconDefault;
        if (icon is not null)
        {
            g.DrawImage(icon, 24, (Height - icon.Height) / 2, icon.Width, icon.Height);
        }

        // Text
        var textColor = _isActive ? Color.White : (_isHovered ? Color.White : UiTheme.SidebarText);
        using var font = _isActive ? UiTheme.FontSemiBold(9.75F) : UiTheme.FontBody(9.75F);
        var textBounds = new Rectangle(52, 0, Width - 64, Height);
        TextRenderer.DrawText(g, Text, font, textBounds, textColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

        // Keyboard focus ring
        if (Focused && ShowFocusCues)
        {
            using var focusPen = new Pen(Color.FromArgb(110, 231, 183), 1.5f) { DashStyle = DashStyle.Dot };
            using var focusPath = UiTheme.RoundedRectPath(Rectangle.Inflate(pillRect, -1, -1), 8);
            g.DrawPath(focusPen, focusPath);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _iconDefault?.Dispose();
            _iconActive?.Dispose();
            _iconDefault = null;
            _iconActive = null;
        }
        base.Dispose(disposing);
    }
}

/// <summary>
/// Clean elevated KPI stat card with tinted vector badge and tabular value display.
/// </summary>
internal sealed class KpiStatCard : RoundedCard
{
    public Label ValueLabel { get; }
    public Label SubLabel { get; }
    private readonly Color _accentColor;
    private readonly Color _softColor;
    private readonly Bitmap _icon;

    public KpiStatCard(string title, UiIconKind iconKind, Color accentColor, Color softColor, string subText = "")
    {
        _accentColor = accentColor;
        _softColor = softColor;
        _icon = UiVectorIcons.Create(iconKind, accentColor, 22);
        Padding = new Padding(20, 18, 20, 18);

        var header = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 24,
            Font = UiTheme.FontSemiBold(8.75F),
            ForeColor = UiTheme.TextSecondary,
            Padding = new Padding(44, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };

        ValueLabel = new Label
        {
            Text = "—",
            Dock = DockStyle.Fill,
            Font = UiTheme.FontDisplay(18.5F, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 6, 0, 0)
        };

        SubLabel = new Label
        {
            Text = subText,
            Dock = DockStyle.Bottom,
            Height = 22,
            Font = UiTheme.FontBody(8.75F),
            ForeColor = UiTheme.TextMuted,
            TextAlign = ContentAlignment.BottomLeft
        };

        Controls.Add(ValueLabel);
        Controls.Add(SubLabel);
        Controls.Add(header);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Top subtle accent strip
        using (var stripPath = UiTheme.RoundedRectPath(new Rectangle(18, 0, 56, 4), 2))
        using (var stripBrush = new SolidBrush(_accentColor))
        {
            g.FillPath(stripBrush, stripPath);
        }

        // Vector icon pill badge
        var badgeRect = new Rectangle(20, 16, 36, 36);
        using (var badgePath = UiTheme.RoundedRectPath(badgeRect, 10))
        using (var badgeBrush = new SolidBrush(_softColor))
        {
            g.FillPath(badgeBrush, badgePath);
        }
        g.DrawImage(_icon, badgeRect.X + 7, badgeRect.Y + 7, _icon.Width, _icon.Height);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _icon.Dispose();
        base.Dispose(disposing);
    }
}
