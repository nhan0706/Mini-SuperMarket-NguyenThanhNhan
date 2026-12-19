#nullable enable
using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

partial class FormMainShell
{
    private System.ComponentModel.IContainer? components = null;
    private Bitmap? _brandIcon;
    private Bitmap? _logoutIcon;
    private Bitmap? _backIcon;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _brandIcon?.Dispose();
            _logoutIcon?.Dispose();
            _backIcon?.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _brandIcon = UiVectorIcons.Create(UiIconKind.Leaf, Color.FromArgb(52, 211, 153), 20);
        _logoutIcon = UiVectorIcons.Create(UiIconKind.LogOut, Color.FromArgb(248, 113, 113), 16);
        _backIcon = UiVectorIcons.Create(UiIconKind.BackArrow, UiTheme.PrimaryPressed, 16);

        panelSidebar = new Panel();
        brandHeader = new Panel();
        lblLogo = new Label();
        lblLogoSub = new Label();
        sidebarDivider = new Panel();
        btnPOS = new SidebarNavButton(UiIconKind.PosCart);
        btnCategory = new SidebarNavButton(UiIconKind.CategoryGrid);
        btnProduct = new SidebarNavButton(UiIconKind.ProductBox);
        btnCustomer = new SidebarNavButton(UiIconKind.Customers);
        btnReports = new SidebarNavButton(UiIconKind.ReportChart);
        btnUserManage = new SidebarNavButton(UiIconKind.UserShield);
        panelUserFooter = new Panel();
        btnLogout = new Button();

        panelTopHeader = new Panel();
        lblTitle = new Label();
        lblUserInfo = new Label();
        roleBadge = new Label();
        btnBack = new Button();
        headerBorder = new Panel();

        panelMainContent = new Panel();
        feedback = new TableLayoutPanel();
        feedbackText = new Label();
        btnConfirm = new Button();
        btnDismiss = new Button();

        panelSidebar.SuspendLayout();
        panelUserFooter.SuspendLayout();
        panelTopHeader.SuspendLayout();
        feedback.SuspendLayout();
        SuspendLayout();

        // Sidebar (Organic Deep Forest-Slate, Width = 240)
        panelSidebar.Name = "panelSidebar";
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Width = 240;
        panelSidebar.BackColor = UiTheme.SidebarBg;
        panelSidebar.Visible = false;

        brandHeader.Name = "brandHeader";
        brandHeader.Dock = DockStyle.Top;
        brandHeader.Height = 76;
        brandHeader.BackColor = UiTheme.SidebarBg;
        brandHeader.Padding = new Padding(58, 16, 12, 10);
        brandHeader.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiTheme.RoundedRectPath(new Rectangle(16, 18, 36, 36), 10);
            using var bg = new SolidBrush(Color.FromArgb(20, 68, 56));
            e.Graphics.FillPath(bg, path);
            if (_brandIcon is not null)
            {
                e.Graphics.DrawImage(_brandIcon, 24, 26, 20, 20);
            }
        };

        lblLogo.Name = "lblLogo";
        lblLogo.Text = "Đời Sống Xanh";
        lblLogo.Dock = DockStyle.Top;
        lblLogo.Height = 24;
        lblLogo.ForeColor = Color.White;
        lblLogo.Font = UiTheme.FontDisplay(12.5F, FontStyle.Bold);

        lblLogoSub.Name = "lblLogoSub";
        lblLogoSub.Text = "MiniMart POS";
        lblLogoSub.Dock = DockStyle.Top;
        lblLogoSub.Height = 18;
        lblLogoSub.ForeColor = UiTheme.SidebarMuted;
        lblLogoSub.Font = UiTheme.FontBody(8.5F);

        brandHeader.Controls.Add(lblLogoSub);
        brandHeader.Controls.Add(lblLogo);

        sidebarDivider.Dock = DockStyle.Top;
        sidebarDivider.Height = 1;
        sidebarDivider.BackColor = UiTheme.SidebarDivider;

        var navSpacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = UiTheme.SidebarBg };

        ConfigureNavButton(btnPOS, "btnPOS", "Bán hàng (POS)", 0);
        ConfigureNavButton(btnCategory, "btnCategory", "Quản lý Danh mục", 1);
        ConfigureNavButton(btnProduct, "btnProduct", "Quản lý Sản phẩm", 2);
        ConfigureNavButton(btnCustomer, "btnCustomer", "Quản lý Khách hàng", 3);
        ConfigureNavButton(btnReports, "btnReports", "Báo cáo Doanh thu", 4);
        ConfigureNavButton(btnUserManage, "btnUserManage", "Quản trị Tài khoản", 5);

        panelUserFooter.Name = "panelUserFooter";
        panelUserFooter.Dock = DockStyle.Bottom;
        panelUserFooter.Height = 68;
        panelUserFooter.Padding = new Padding(14, 12, 14, 14);
        panelUserFooter.BackColor = UiTheme.SidebarFooterBg;

        btnLogout.Name = "btnLogout";
        btnLogout.Text = "  Đăng xuất";
        btnLogout.Image = _logoutIcon;
        btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
        btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
        btnLogout.Dock = DockStyle.Fill;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 1;
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(62, 34, 38);
        btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 29, 29);
        btnLogout.BackColor = Color.FromArgb(35, 25, 29);
        btnLogout.ForeColor = Color.FromArgb(254, 202, 202);
        btnLogout.Font = UiTheme.FontSemiBold(9.5F);
        btnLogout.Padding = new Padding(12, 0, 12, 0);
        btnLogout.TextAlign = ContentAlignment.MiddleCenter;
        btnLogout.Cursor = Cursors.Hand;
        panelUserFooter.Controls.Add(btnLogout);

        // DockStyle.Top stacks from highest child index down to 0
        panelSidebar.Controls.Add(panelUserFooter);
        panelSidebar.Controls.Add(btnUserManage);
        panelSidebar.Controls.Add(btnReports);
        panelSidebar.Controls.Add(btnCustomer);
        panelSidebar.Controls.Add(btnProduct);
        panelSidebar.Controls.Add(btnCategory);
        panelSidebar.Controls.Add(btnPOS);
        panelSidebar.Controls.Add(navSpacer);
        panelSidebar.Controls.Add(sidebarDivider);
        panelSidebar.Controls.Add(brandHeader);

        // Top Header (Clean Elevated Surface)
        panelTopHeader.Name = "panelTopHeader";
        panelTopHeader.Dock = DockStyle.Top;
        panelTopHeader.Height = 64;
        panelTopHeader.BackColor = UiTheme.Surface;
        panelTopHeader.Visible = false;

        var headerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Padding = new Padding(20, 0, 20, 0),
            BackColor = UiTheme.Surface
        };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        btnBack.Name = "btnBack";
        btnBack.Text = " Quay lại";
        btnBack.Image = _backIcon;
        btnBack.ImageAlign = ContentAlignment.MiddleLeft;
        btnBack.TextImageRelation = TextImageRelation.ImageBeforeText;
        btnBack.AutoSize = true;
        btnBack.Visible = false;
        btnBack.Anchor = AnchorStyles.Left;
        btnBack.Margin = new Padding(0, 13, 14, 13);
        UiTheme.StyleButton(btnBack, ButtonVariant.Secondary);
        btnBack.MinimumSize = new Size(96, 36);

        lblTitle.Name = "lblTitle";
        lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.UseMnemonic = false;
        lblTitle.Font = UiTheme.FontDisplay(13.5F, FontStyle.Bold);
        lblTitle.ForeColor = UiTheme.TextPrimary;
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblUserInfo.Name = "lblUserInfo";
        lblUserInfo.Text = "Nhân viên: ...";
        lblUserInfo.AutoSize = true;
        lblUserInfo.UseMnemonic = false;
        lblUserInfo.Dock = DockStyle.Fill;
        lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
        lblUserInfo.Font = UiTheme.FontBody(9.5F);
        lblUserInfo.ForeColor = UiTheme.TextSecondary;
        lblUserInfo.Margin = new Padding(12, 0, 12, 0);

        roleBadge.Name = "roleBadge";
        roleBadge.Text = "ROLE";
        roleBadge.AutoSize = true;
        roleBadge.UseMnemonic = false;
        roleBadge.Anchor = AnchorStyles.Right;
        roleBadge.Font = UiTheme.FontSemiBold(8.5F);
        roleBadge.BackColor = UiTheme.PrimarySoft;
        roleBadge.ForeColor = UiTheme.PrimaryPressed;
        roleBadge.Padding = new Padding(10, 5, 10, 5);
        roleBadge.Margin = Padding.Empty;

        headerLayout.Controls.Add(btnBack, 0, 0);
        headerLayout.Controls.Add(lblTitle, 1, 0);
        headerLayout.Controls.Add(lblUserInfo, 2, 0);
        headerLayout.Controls.Add(roleBadge, 3, 0);

        headerBorder.Dock = DockStyle.Bottom;
        headerBorder.Height = 1;
        headerBorder.BackColor = UiTheme.Border;

        panelTopHeader.Controls.Add(headerLayout);
        panelTopHeader.Controls.Add(headerBorder);

        // Main Workspace Host
        panelMainContent.Name = "panelMainContent";
        panelMainContent.Dock = DockStyle.Fill;
        panelMainContent.BackColor = UiTheme.CanvasBg;

        // Inline Notification / Confirmation Bar (zero OS popup spam)
        feedback.Name = "feedback";
        feedback.ColumnCount = 3;
        feedback.RowCount = 1;
        feedback.AutoSize = true;
        feedback.Dock = DockStyle.Bottom;
        feedback.Padding = new Padding(20, 10, 20, 10);
        feedback.BackColor = UiTheme.PrimarySoft;
        feedback.Visible = false;
        feedback.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        feedback.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        feedback.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        feedbackText.Name = "feedbackText";
        feedbackText.AutoSize = true;
        feedbackText.Dock = DockStyle.Fill;
        feedbackText.Font = UiTheme.FontSemiBold(9.5F);
        feedbackText.TextAlign = ContentAlignment.MiddleLeft;
        feedbackText.ForeColor = UiTheme.PrimaryPressed;

        btnConfirm.Name = "btnConfirm";
        btnConfirm.Text = "Xác nhận";
        btnConfirm.AutoSize = true;
        btnConfirm.Margin = new Padding(8, 0, 6, 0);
        UiTheme.StyleButton(btnConfirm, ButtonVariant.Primary);
        btnConfirm.MinimumSize = new Size(92, 32);

        btnDismiss.Name = "btnDismiss";
        btnDismiss.Text = "Đóng";
        btnDismiss.AutoSize = true;
        btnDismiss.Margin = Padding.Empty;
        UiTheme.StyleButton(btnDismiss, ButtonVariant.Ghost);
        btnDismiss.MinimumSize = new Size(76, 32);

        feedback.Controls.Add(feedbackText, 0, 0);
        feedback.Controls.Add(btnConfirm, 1, 0);
        feedback.Controls.Add(btnDismiss, 2, 0);

        // Fill at index 0, Bottom/Top next, Left at highest index
        Controls.Add(panelMainContent);
        Controls.Add(feedback);
        Controls.Add(panelTopHeader);
        Controls.Add(panelSidebar);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiTheme.CanvasBg;
        ClientSize = new Size(1320, 780);
        MinimumSize = new Size(1024, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Name = "FormMainShell";
        Text = "Đời Sống Xanh — Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";

        Load += FormMainShell_Load;
        btnPOS.Click += btnPOS_Click;
        btnCategory.Click += btnCategory_Click;
        btnProduct.Click += btnProduct_Click;
        btnCustomer.Click += btnCustomer_Click;
        btnReports.Click += btnReports_Click;
        btnUserManage.Click += btnUserManage_Click;
        btnLogout.Click += btnLogout_Click;

        panelSidebar.ResumeLayout(false);
        panelUserFooter.ResumeLayout(false);
        panelTopHeader.ResumeLayout(false);
        feedback.ResumeLayout(false);
        feedback.PerformLayout();
        ResumeLayout(false);
    }

    private static void ConfigureNavButton(SidebarNavButton button, string name, string text, int tabIndex)
    {
        button.Name = name;
        button.Text = text;
        button.TabIndex = tabIndex;
        button.AccessibleName = text;
    }

    private Panel panelSidebar = null!;
    private Panel brandHeader = null!;
    private Label lblLogo = null!;
    private Label lblLogoSub = null!;
    private Panel sidebarDivider = null!;
    private SidebarNavButton btnPOS = null!;
    private SidebarNavButton btnCategory = null!;
    private SidebarNavButton btnProduct = null!;
    private SidebarNavButton btnCustomer = null!;
    private SidebarNavButton btnReports = null!;
    private SidebarNavButton btnUserManage = null!;
    private Panel panelUserFooter = null!;
    private Button btnLogout = null!;
    private Panel panelTopHeader = null!;
    private Label lblTitle = null!;
    private Label lblUserInfo = null!;
    private Label roleBadge = null!;
    private Button btnBack = null!;
    private Panel headerBorder = null!;
    private Panel panelMainContent = null!;
    private TableLayoutPanel feedback = null!;
    private Label feedbackText = null!;
    private Button btnConfirm = null!;
    private Button btnDismiss = null!;
}
