#nullable enable
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace MiniSupermarket.WinForms;

/// <summary>
/// Semantic Design System tokens generated via UI/UX Pro Max (Organic Biophilic Retail POS).
/// All colors are calibrated for WCAG AA (>= 4.5:1 text contrast on surfaces and buttons).
/// </summary>
internal static class UiTheme
{
    // Brand & Accent (Organic Emerald)
    internal static readonly Color Primary = Color.FromArgb(4, 120, 87);          // #047857 (5.48:1 with White)
    internal static readonly Color PrimaryHover = Color.FromArgb(6, 95, 70);      // #065F46
    internal static readonly Color PrimaryPressed = Color.FromArgb(6, 78, 59);    // #064E3B
    internal static readonly Color PrimaryAccent = Color.FromArgb(5, 150, 105);   // #059669
    internal static readonly Color PrimarySoft = Color.FromArgb(236, 253, 245);   // #ECFDF5
    internal static readonly Color PrimaryTint = Color.FromArgb(209, 250, 229);   // #D1FAE5
    internal static readonly Color PrimaryBorder = Color.FromArgb(167, 243, 208); // #A7F3D0

    // Sidebar Dark Forest-Slate Surface
    internal static readonly Color SidebarBg = Color.FromArgb(15, 32, 30);        // #0F201E
    internal static readonly Color SidebarFooterBg = Color.FromArgb(11, 24, 22);  // #0B1816
    internal static readonly Color SidebarHover = Color.FromArgb(24, 52, 48);     // #183430
    internal static readonly Color SidebarActiveBg = Color.FromArgb(20, 68, 56);  // #144438
    internal static readonly Color SidebarText = Color.FromArgb(226, 240, 234);   // #E2F0EA
    internal static readonly Color SidebarMuted = Color.FromArgb(148, 179, 169);  // #94B3A9
    internal static readonly Color SidebarDivider = Color.FromArgb(30, 58, 53);   // #1E3A35

    // Light Surfaces & Borders
    internal static readonly Color CanvasBg = Color.FromArgb(243, 247, 245);      // #F3F7F5
    internal static readonly Color Surface = Color.White;                         // #FFFFFF
    internal static readonly Color SurfaceMuted = Color.FromArgb(248, 251, 249);  // #F8FBF9
    internal static readonly Color InputBg = Color.FromArgb(250, 252, 251);       // #FAFCFB
    internal static readonly Color Border = Color.FromArgb(214, 228, 221);        // #D6E4DD
    internal static readonly Color BorderStrong = Color.FromArgb(182, 206, 195);  // #B6CEC3

    // Typography Colors (WCAG AA/AAA)
    internal static readonly Color TextPrimary = Color.FromArgb(15, 41, 34);      // #0F2922
    internal static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);   // #475569
    internal static readonly Color TextMuted = Color.FromArgb(100, 116, 139);     // #64748B

    // Semantic Status Colors
    internal static readonly Color Danger = Color.FromArgb(220, 38, 38);          // #DC2626
    internal static readonly Color DangerHover = Color.FromArgb(185, 28, 28);     // #B91C1C
    internal static readonly Color DangerSoft = Color.FromArgb(254, 242, 242);    // #FEF2F2
    internal static readonly Color DangerBorder = Color.FromArgb(254, 202, 202);  // #FECACA

    internal static readonly Color Info = Color.FromArgb(2, 132, 199);            // #0284C7
    internal static readonly Color InfoSoft = Color.FromArgb(240, 249, 255);      // #F0F9FF
    internal static readonly Color InfoBorder = Color.FromArgb(186, 230, 253);    // #BAE6FD

    internal static readonly Color Amber = Color.FromArgb(180, 83, 9);            // #B45309
    internal static readonly Color AmberSoft = Color.FromArgb(255, 251, 235);     // #FFFBEB
    internal static readonly Color AmberBorder = Color.FromArgb(253, 230, 138);   // #FDE68A

    // Spacing Rhythm (4/8px scale)
    internal const int SpaceXs = 4;
    internal const int SpaceSm = 8;
    internal const int SpaceMd = 12;
    internal const int SpaceLg = 16;
    internal const int SpaceXl = 24;
    internal const int RadiusCard = 12;
    internal const int RadiusControl = 8;

    // Typography Tokens
    private static readonly string UiFontName = ResolveFont("Segoe UI Variable Text", "Segoe UI");
    private static readonly string DisplayFontName = ResolveFont("Segoe UI Variable Display", "Segoe UI");
    private static readonly string MonoFontName = ResolveFont("Cascadia Mono", "Consolas");

    internal static Font FontDisplay(float size, FontStyle style = FontStyle.Bold) => new(DisplayFontName, size, style);
    internal static Font FontBody(float size = 9.75F, FontStyle style = FontStyle.Regular) => new(UiFontName, size, style);
    internal static Font FontSemiBold(float size = 9.75F) => new(UiFontName, size, FontStyle.Bold);
    internal static Font FontMono(float size = 10F, FontStyle style = FontStyle.Regular) => new(MonoFontName, size, style);

    private static string ResolveFont(string preferred, string fallback)
    {
        using var test = new Font(preferred, 10F);
        return string.Equals(test.Name, preferred, StringComparison.OrdinalIgnoreCase) ? preferred : fallback;
    }

    internal static GraphicsPath RoundedRectPath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        int d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (d <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    internal static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.GridColor = Color.FromArgb(228, 237, 232);
        grid.EnableHeadersVisualStyles = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.RowTemplate.Height = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 42;

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(236, 244, 240),
            ForeColor = TextPrimary,
            Font = FontSemiBold(9.5F),
            SelectionBackColor = Color.FromArgb(236, 244, 240),
            SelectionForeColor = TextPrimary,
            Padding = new Padding(10, 0, 10, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface,
            ForeColor = TextPrimary,
            Font = FontBody(9.5F),
            SelectionBackColor = PrimaryTint,
            SelectionForeColor = PrimaryPressed,
            Padding = new Padding(10, 4, 10, 4)
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = SurfaceMuted,
            ForeColor = TextPrimary,
            Font = FontBody(9.5F),
            SelectionBackColor = PrimaryTint,
            SelectionForeColor = PrimaryPressed,
            Padding = new Padding(10, 4, 10, 4)
        };

        // Bật DoubleBuffered qua reflection để cuộn mượt không giật
        typeof(DataGridView)
            .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(grid, true);
    }

    internal static void StyleTextBox(TextBox box)
    {
        box.BorderStyle = BorderStyle.FixedSingle;
        box.BackColor = box.ReadOnly ? SurfaceMuted : Surface;
        box.ForeColor = TextPrimary;
        box.Font = FontBody(10F);
    }

    internal static void StyleComboBox(ComboBox combo)
    {
        combo.FlatStyle = FlatStyle.Flat;
        combo.BackColor = Surface;
        combo.ForeColor = TextPrimary;
        combo.Font = FontBody(9.75F);
    }

    internal static void StyleNumeric(NumericUpDown numeric)
    {
        numeric.BorderStyle = BorderStyle.FixedSingle;
        numeric.BackColor = Surface;
        numeric.ForeColor = TextPrimary;
        numeric.Font = FontBody(10F);
    }

    internal static void StyleButton(Button button, ButtonVariant variant = ButtonVariant.Secondary)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
        button.Font = FontSemiBold(9.5F);
        button.MinimumSize = new Size(Math.Max(button.MinimumSize.Width, 84), Math.Max(button.MinimumSize.Height, 36));
        button.Padding = new Padding(12, 0, 12, 0);

        switch (variant)
        {
            case ButtonVariant.Primary:
                button.BackColor = Primary;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = PrimaryHover;
                button.FlatAppearance.MouseDownBackColor = PrimaryPressed;
                break;

            case ButtonVariant.Danger:
                button.BackColor = Danger;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = DangerHover;
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
                break;

            case ButtonVariant.SoftDanger:
                button.BackColor = DangerSoft;
                button.ForeColor = DangerHover;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = DangerBorder;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
                button.FlatAppearance.MouseDownBackColor = DangerBorder;
                break;

            case ButtonVariant.Ghost:
                button.BackColor = Surface;
                button.ForeColor = TextSecondary;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = SurfaceMuted;
                button.FlatAppearance.MouseDownBackColor = PrimarySoft;
                break;

            default:
                button.BackColor = PrimarySoft;
                button.ForeColor = PrimaryPressed;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = PrimaryBorder;
                button.FlatAppearance.MouseOverBackColor = PrimaryTint;
                button.FlatAppearance.MouseDownBackColor = PrimaryBorder;
                break;
        }
    }

    internal static void StyleFieldLabel(Label label)
    {
        label.ForeColor = TextSecondary;
        label.Font = FontSemiBold(9F);
    }

    internal static void EnableDoubleBuffer(Control control)
    {
        typeof(Control)
            .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(control, true);
    }

    private const int WmSetRedraw = 0x000B;
    private const uint RdwInvalidate = 0x0001;
    private const uint RdwErase = 0x0004;
    private const uint RdwAllChildren = 0x0080;
    private const uint RdwUpdateNow = 0x0100;
    private const uint RdwFrame = 0x0400;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

    private static readonly Dictionary<Control, int> RedrawDepth = new();

    internal static IDisposable FreezeRedraw(Control root) => new RedrawScope(root);

    private sealed class RedrawScope : IDisposable
    {
        private readonly Control _root;
        private readonly bool _acquired;
        private bool _disposed;

        public RedrawScope(Control root)
        {
            _root = root;
            if (root.IsDisposed) return;

            int depth = RedrawDepth.TryGetValue(root, out var current) ? current : 0;
            RedrawDepth[root] = depth + 1;
            _acquired = true;

            if (depth == 0)
            {
                if (root.IsHandleCreated)
                {
                    SendMessage(root.Handle, WmSetRedraw, IntPtr.Zero, IntPtr.Zero);
                }
                root.SuspendLayout();
            }
        }

        public void Dispose()
        {
            if (_disposed || !_acquired) return;
            _disposed = true;

            if (!RedrawDepth.TryGetValue(_root, out var current)) return;
            if (current > 1)
            {
                RedrawDepth[_root] = current - 1;
                return;
            }

            RedrawDepth.Remove(_root);
            if (_root.IsDisposed) return;

            _root.ResumeLayout(true);
            _root.PerformLayout();
            if (_root.IsHandleCreated)
            {
                SendMessage(_root.Handle, WmSetRedraw, new IntPtr(1), IntPtr.Zero);
                RedrawWindow(_root.Handle, IntPtr.Zero, IntPtr.Zero,
                    RdwErase | RdwFrame | RdwInvalidate | RdwAllChildren | RdwUpdateNow);
            }
        }
    }
}

internal enum ButtonVariant
{
    Primary,
    Secondary,
    Danger,
    SoftDanger,
    Ghost
}
