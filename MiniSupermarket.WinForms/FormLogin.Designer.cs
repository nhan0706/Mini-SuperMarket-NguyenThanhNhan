#nullable enable
using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

partial class FormLogin
{
    private System.ComponentModel.IContainer? components = null;
    private Bitmap? _leafBrandIcon;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _leafBrandIcon?.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _leafBrandIcon = UiVectorIcons.Create(UiIconKind.Leaf, Color.FromArgb(52, 211, 153), 28);

        var split = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Left Brand Showcase Panel (Organic Forest-Slate)
        brandPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.SidebarBg,
            Padding = new Padding(44, 48, 44, 40)
        };
        UiTheme.EnableDoubleBuffer(brandPanel);
        brandPanel.Paint += BrandPanel_Paint;

        var brandStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.Transparent
        };
        brandStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        brandStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        brandStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        brandStack.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        brandStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var badgeHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        badgeHost.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiTheme.RoundedRectPath(new Rectangle(0, 6, 52, 52), 14);
            using var bg = new SolidBrush(Color.FromArgb(20, 68, 56));
            using var border = new Pen(Color.FromArgb(35, 110, 90), 1);
            e.Graphics.FillPath(bg, path);
            e.Graphics.DrawPath(border, path);
            if (_leafBrandIcon is not null)
            {
                e.Graphics.DrawImage(_leafBrandIcon, 12, 18, 28, 28);
            }
        };

        var lblBrandTitle = new Label
        {
            Text = "ĐỜI SỐNG XANH",
            AutoSize = true,
            Font = UiTheme.FontDisplay(24F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 14, 0, 6)
        };

        var lblBrandSubtitle = new Label
        {
            Text = "Hệ thống Quản lý Bán lẻ, Quầy POS & Tồn kho\ndành cho Siêu thị Mini theo kiến trúc Single-Form Shell.",
            AutoSize = true,
            UseMnemonic = false,
            MaximumSize = new Size(440, 0),
            Font = UiTheme.FontBody(10.5F),
            ForeColor = UiTheme.SidebarMuted,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 24)
        };

        var featureStack = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 12, 0, 0)
        };
        featureStack.Controls.Add(CreateRoleHighlight("Admin · Quản trị hệ thống", "Toàn quyền POS, danh mục, sản phẩm, báo cáo KPI & tài khoản."));
        featureStack.Controls.Add(CreateRoleHighlight("Cashier · Quầy thu ngân POS", "Quét mã vạch, tính tiền thừa nhanh và tích điểm khách hàng."));
        featureStack.Controls.Add(CreateRoleHighlight("Warehouse · Thủ kho", "Quản lý nhóm hàng, lọc sản phẩm và điều chỉnh tồn kho."));

        var lblBrandFooter = new Label
        {
            Text = "ASP.NET Core 9 Web API · EF Core MySQL · JWT RBAC",
            AutoSize = true,
            Font = UiTheme.FontBody(8.75F),
            ForeColor = Color.FromArgb(115, 150, 139),
            BackColor = Color.Transparent,
            Margin = new Padding(0, 12, 0, 0)
        };

        brandStack.Controls.Add(badgeHost, 0, 0);
        brandStack.Controls.Add(lblBrandTitle, 0, 1);
        brandStack.Controls.Add(lblBrandSubtitle, 0, 2);
        brandStack.Controls.Add(featureStack, 0, 3);
        brandStack.Controls.Add(lblBrandFooter, 0, 4);
        brandPanel.Controls.Add(brandStack);

        // Right Centered Sign-In Card (centered natively via TableLayoutPanel so it never jumps from 0,0)
        rightCanvas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.CanvasBg,
            ColumnCount = 3,
            RowCount = 3,
            Margin = Padding.Empty
        };
        UiTheme.EnableDoubleBuffer(rightCanvas);
        rightCanvas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rightCanvas.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        rightCanvas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rightCanvas.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        rightCanvas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightCanvas.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        loginCard = new RoundedCard
        {
            Size = new Size(440, 476),
            MinimumSize = new Size(440, 476),
            CornerRadius = 16,
            FillColor = UiTheme.Surface,
            BorderColor = UiTheme.Border,
            Padding = new Padding(32, 30, 32, 28),
            Margin = new Padding(20)
        };

        var cardLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 10
        };
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 9; i++) cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblTitle = new Label
        {
            Name = "lblTitle",
            Text = "Đăng nhập hệ thống",
            AutoSize = true,
            Font = UiTheme.FontDisplay(18F, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            Margin = new Padding(0, 0, 0, 4)
        };

        var lblSub = new Label
        {
            Text = "Nhập tài khoản nhân viên để tự động mở đúng phân hệ vai trò.",
            AutoSize = true,
            MaximumSize = new Size(370, 0),
            Font = UiTheme.FontBody(9.5F),
            ForeColor = UiTheme.TextSecondary,
            Margin = new Padding(0, 0, 0, 20)
        };

        lblUser = new Label
        {
            Name = "lblUser",
            Text = "Tên đăng nhập",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 6)
        };
        UiTheme.StyleFieldLabel(lblUser);

        txtUser = new TextBox
        {
            Name = "txtUser",
            Dock = DockStyle.Fill,
            PlaceholderText = "Ví dụ: admin01, cashier01, ware01",
            TabIndex = 0,
            Margin = new Padding(0, 0, 0, 14)
        };
        UiTheme.StyleTextBox(txtUser);

        lblPass = new Label
        {
            Name = "lblPass",
            Text = "Mật khẩu",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 6)
        };
        UiTheme.StyleFieldLabel(lblPass);

        var passRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10)
        };
        passRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        passRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        txtPass = new TextBox
        {
            Name = "txtPass",
            Dock = DockStyle.Fill,
            PlaceholderText = "Nhập mật khẩu (mặc định: 123456)",
            UseSystemPasswordChar = true,
            TabIndex = 1,
            Margin = new Padding(0, 2, 8, 2)
        };
        UiTheme.StyleTextBox(txtPass);

        btnTogglePass = new Button
        {
            Name = "btnTogglePass",
            Text = "Hiện",
            AutoSize = true,
            MinimumSize = new Size(64, 30),
            TabIndex = 2,
            Margin = Padding.Empty
        };
        UiTheme.StyleButton(btnTogglePass, ButtonVariant.Ghost);
        btnTogglePass.MinimumSize = new Size(64, 30);
        btnTogglePass.Click += (_, _) =>
        {
            txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
            btnTogglePass.Text = txtPass.UseSystemPasswordChar ? "Hiện" : "Ẩn";
        };
        passRow.Controls.Add(txtPass, 0, 0);
        passRow.Controls.Add(btnTogglePass, 1, 0);

        lblError = new Label
        {
            Name = "lblError",
            Dock = DockStyle.Fill,
            AutoSize = true,
            MaximumSize = new Size(370, 0),
            Visible = false,
            BackColor = UiTheme.DangerSoft,
            ForeColor = UiTheme.DangerHover,
            Font = UiTheme.FontSemiBold(9F),
            Padding = new Padding(10, 8, 10, 8),
            Margin = new Padding(0, 4, 0, 12)
        };

        btnLogin = new Button
        {
            Name = "btnLogin",
            Text = "Đăng nhập vào hệ thống",
            Dock = DockStyle.Top,
            Height = 44,
            TabIndex = 3,
            Margin = new Padding(0, 6, 0, 16)
        };
        UiTheme.StyleButton(btnLogin, ButtonVariant.Primary);
        btnLogin.Font = UiTheme.FontSemiBold(10.5F);
        btnLogin.Click += btnLogin_Click;

        var lblQuick = new Label
        {
            Text = "Điền nhanh tài khoản mẫu (mật khẩu: 123456):",
            AutoSize = true,
            Font = UiTheme.FontBody(8.5F),
            ForeColor = UiTheme.TextMuted,
            Margin = new Padding(0, 2, 0, 6)
        };

        var quickSection = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Margin = Padding.Empty
        };
        quickSection.Controls.Add(CreateQuickFillChip("admin01", "Admin"));
        quickSection.Controls.Add(CreateQuickFillChip("cashier01", "Cashier"));
        quickSection.Controls.Add(CreateQuickFillChip("ware01", "Warehouse"));

        cardLayout.Controls.Add(lblTitle, 0, 0);
        cardLayout.Controls.Add(lblSub, 0, 1);
        cardLayout.Controls.Add(lblUser, 0, 2);
        cardLayout.Controls.Add(txtUser, 0, 3);
        cardLayout.Controls.Add(lblPass, 0, 4);
        cardLayout.Controls.Add(passRow, 0, 5);
        cardLayout.Controls.Add(lblError, 0, 6);
        cardLayout.Controls.Add(btnLogin, 0, 7);
        cardLayout.Controls.Add(lblQuick, 0, 8);
        cardLayout.Controls.Add(quickSection, 0, 9);

        loginCard.Controls.Add(cardLayout);
        rightCanvas.Controls.Add(loginCard, 1, 1);

        split.Controls.Add(brandPanel, 0, 0);
        split.Controls.Add(rightCanvas, 1, 0);
        Controls.Add(split);

        DoubleBuffered = true;
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiTheme.CanvasBg;
        ClientSize = new Size(1280, 720);
        FormBorderStyle = FormBorderStyle.None;
        Name = "FormLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập - Đời Sống Xanh";

        Load += (_, _) => txtUser.Focus();
    }

    private Button CreateQuickFillChip(string username, string roleLabel)
    {
        var chip = new Button
        {
            Text = $"{username} ({roleLabel})",
            AutoSize = true,
            Margin = new Padding(0, 2, 6, 2)
        };
        UiTheme.StyleButton(chip, ButtonVariant.Secondary);
        chip.MinimumSize = new Size(0, 28);
        chip.Padding = new Padding(8, 0, 8, 0);
        chip.Font = UiTheme.FontSemiBold(8.25F);
        chip.Click += (_, _) =>
        {
            txtUser.Text = username;
            txtPass.Text = "123456";
            lblError.Visible = false;
            btnLogin.Focus();
        };
        return chip;
    }

    private static Control CreateRoleHighlight(string title, string desc)
    {
        var box = new RoundedCard
        {
            Size = new Size(420, 66),
            CornerRadius = 10,
            FillColor = Color.FromArgb(20, 44, 40),
            BorderColor = Color.FromArgb(32, 72, 65),
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(0, 0, 0, 10)
        };

        var lblT = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 20,
            UseMnemonic = false,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = Color.FromArgb(167, 243, 208),
            BackColor = Color.Transparent
        };
        var lblD = new Label
        {
            Text = desc,
            Dock = DockStyle.Fill,
            UseMnemonic = false,
            Font = UiTheme.FontBody(8.75F),
            ForeColor = UiTheme.SidebarText,
            BackColor = Color.Transparent
        };
        box.Controls.Add(lblD);
        box.Controls.Add(lblT);
        return box;
    }

    private void BrandPanel_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var glow1 = new SolidBrush(Color.FromArgb(18, 52, 211, 153));
        using var glow2 = new SolidBrush(Color.FromArgb(14, 16, 185, 129));
        g.FillEllipse(glow1, brandPanel.Width - 180, -90, 320, 320);
        g.FillEllipse(glow2, -110, brandPanel.Height - 200, 340, 340);
    }

    private Panel brandPanel = null!;
    private TableLayoutPanel rightCanvas = null!;
    private RoundedCard loginCard = null!;
    private Label lblTitle = null!;
    private Label lblUser = null!;
    private Label lblPass = null!;
    private Label lblError = null!;
    private TextBox txtUser = null!;
    private TextBox txtPass = null!;
    private Button btnTogglePass = null!;
    private Button btnLogin = null!;
}
