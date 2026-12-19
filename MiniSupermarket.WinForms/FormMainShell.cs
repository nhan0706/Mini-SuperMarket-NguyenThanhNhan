#nullable enable
namespace MiniSupermarket.WinForms;

internal enum FeedbackKind
{
    Info,
    Success,
    Warning,
    Error,
    Confirm
}

public partial class FormMainShell : Form
{
    private Form? _activeForm;
    private Control? _currentPage;
    private Control? _parentPage;
    private string _rootTitle = "BÀN LÀM VIỆC HỆ THỐNG";
    private TaskCompletionSource<bool>? _pageResult;
    private TaskCompletionSource<bool>? _confirmation;

    public FormMainShell()
    {
        InitializeComponent();
        DoubleBuffered = true;
        UiTheme.EnableDoubleBuffer(panelMainContent);
        UiTheme.EnableDoubleBuffer(panelSidebar);
        UiTheme.EnableDoubleBuffer(panelTopHeader);
        btnBack.Click += (_, _) => ReturnToParent(false);
        btnConfirm.Click += (_, _) => ResolveConfirmation(true);
        btnDismiss.Click += (_, _) => ResolveConfirmation(false);
    }

    private void FormMainShell_Load(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
        {
            ShowLoginScreen();
            return;
        }

        ActivateAuthenticatedShell();
    }

    /// <summary>
    /// Hiển thị màn hình đăng nhập nhúng ngay trong cùng cửa sổ FormMainShell (Single-Window UX).
    /// </summary>
    private void ShowLoginScreen()
    {
        using (UiTheme.FreezeRedraw(this))
        {
            if (_parentPage is not null)
            {
                ReturnToParentCore(false);
            }

            ResolveConfirmation(false);
            CloseActiveForm();

            SessionManager.Clear();
            panelSidebar.Visible = false;
            panelTopHeader.Visible = false;
            feedback.Visible = false;
            Text = "Đời Sống Xanh — Đăng nhập hệ thống";

            var loginForm = new FormLogin
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                Bounds = panelMainContent.ClientRectangle
            };
            loginForm.SignedIn += (_, _) => ActivateAuthenticatedShell();

            _activeForm = loginForm;
            _currentPage = loginForm;
            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(loginForm);
            panelMainContent.Tag = loginForm;
            AcceptButton = loginForm.AcceptButton;
            loginForm.BringToFront();
            loginForm.Show();
        }
    }

    private void ActivateAuthenticatedShell()
    {
        using (UiTheme.FreezeRedraw(this))
        {
            // 1. Hiển thị thông tin phiên người dùng đăng nhập trên Top Header
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername}";
            roleBadge.Text = SessionManager.CurrentRole.ToUpperInvariant();
            ApplyRoleBadgeStyle(SessionManager.CurrentRole);
            Text = $"Đời Sống Xanh — MiniMart POS ({SessionManager.CurrentUsername} · {SessionManager.CurrentRole})";

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access)
            if (!ApplyRolePermissions(SessionManager.CurrentRole))
            {
                return;
            }

            // Gỡ FormLogin trước khi hiện Sidebar/Header để tránh FormLogin bị ép layout 1 khung hình
            CloseActiveForm();
            panelMainContent.Controls.Clear();

            panelSidebar.Visible = true;
            panelTopHeader.Visible = true;

            // 3. Mở màn hình mặc định tương ứng với vai trò ngay trong cùng khung redraw đóng băng
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }
    }

    private void ApplyRoleBadgeStyle(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN":
                roleBadge.BackColor = UiTheme.PrimarySoft;
                roleBadge.ForeColor = UiTheme.PrimaryPressed;
                break;
            case "CASHIER":
                roleBadge.BackColor = UiTheme.InfoSoft;
                roleBadge.ForeColor = UiTheme.Info;
                break;
            case "WAREHOUSE":
                roleBadge.BackColor = UiTheme.AmberSoft;
                roleBadge.ForeColor = UiTheme.Amber;
                break;
            default:
                roleBadge.BackColor = UiTheme.DangerSoft;
                roleBadge.ForeColor = UiTheme.DangerHover;
                break;
        }
    }

    private void CloseActiveForm()
    {
        if (_activeForm is not null)
        {
            _activeForm.Close();
            _activeForm.Dispose();
            _activeForm = null;
        }
        _currentPage = null;
    }

    /// <summary>
    /// Hàm nhúng động một Form con vào vùng panelMainContent
    /// </summary>
    private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
    {
        using (UiTheme.FreezeRedraw(this))
        {
            if (_parentPage is not null)
            {
                ReturnToParentCore(false);
            }

            ResolveConfirmation(false);
            CloseActiveForm();

            HighlightActiveButton(senderButton);
            _activeForm = childForm;
            _currentPage = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.Bounds = panelMainContent.ClientRectangle;

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;

            _rootTitle = screenTitle;
            lblTitle.Text = screenTitle;
            AcceptButton = childForm.AcceptButton;
            childForm.BringToFront();
            childForm.Show();
        }
    }

    /// <summary>
    /// Làm nổi bật nút menu bên Sidebar đang được chọn
    /// </summary>
    private void HighlightActiveButton(Button activeButton)
    {
        foreach (Control ctrl in panelSidebar.Controls)
        {
            if (ctrl is SidebarNavButton nav)
            {
                nav.IsActive = nav == activeButton;
            }
            else if (ctrl is Button btn && btn != btnLogout)
            {
                btn.BackColor = btn == activeButton ? UiTheme.SidebarActiveBg : UiTheme.SidebarBg;
            }
        }
    }

    /// <summary>
    /// Phân định quyền truy cập hiển thị theo vai trò người dùng
    /// </summary>
    private bool ApplyRolePermissions(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN":
                btnPOS.Visible = true;
                btnCategory.Visible = true;
                btnProduct.Visible = true;
                btnCustomer.Visible = true;
                btnReports.Visible = true;
                btnUserManage.Visible = true;
                return true;

            case "CASHIER":
                btnPOS.Visible = true;
                btnCustomer.Visible = true;
                btnCategory.Visible = false;
                btnProduct.Visible = false;
                btnReports.Visible = false;
                btnUserManage.Visible = false;
                return true;

            case "WAREHOUSE":
                btnPOS.Visible = false;
                btnCustomer.Visible = false;
                btnReports.Visible = false;
                btnUserManage.Visible = false;
                btnCategory.Visible = true;
                btnProduct.Visible = true;
                return true;

            default:
                ShowLoginScreen();
                ShowFeedback("Tài khoản chưa được cấp quyền hạn hợp lệ!", FeedbackKind.Error);
                return false;
        }
    }

    /// <summary>
    /// Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò
    /// </summary>
    private void OpenDefaultScreenByRole(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN":
                OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                break;
            case "WAREHOUSE":
                OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                break;
            case "CASHIER":
                OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                break;
        }
    }

    private bool EnsureRoleAccess(string denyMessage, params string[] allowedRoles)
    {
        if (allowedRoles.Any(role => string.Equals(SessionManager.CurrentRole, role, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        ShowFeedback(denyMessage, FeedbackKind.Error);
        return false;
    }

    // 1. Quản lý Danh mục (Admin & Warehouse)
    private void btnCategory_Click(object? sender, EventArgs e)
    {
        if (!EnsureRoleAccess("Từ chối: Bạn không có quyền quản lý danh mục nhóm hàng!", "Admin", "Warehouse")) return;
        OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
    }

    // 2. Bán hàng POS (Admin & Cashier)
    private void btnPOS_Click(object? sender, EventArgs e)
    {
        if (!EnsureRoleAccess("Từ chối: Bạn không có quyền truy cập màn hình bán hàng POS!", "Admin", "Cashier")) return;
        OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
    }

    // 3. Quản lý Sản phẩm (Admin & Warehouse)
    private void btnProduct_Click(object? sender, EventArgs e)
    {
        if (!EnsureRoleAccess("Từ chối: Bạn không có quyền quản lý sản phẩm và kho hàng!", "Admin", "Warehouse")) return;
        OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
    }

    // 4. Quản lý Khách hàng (Admin & Cashier)
    private void btnCustomer_Click(object? sender, EventArgs e)
    {
        if (!EnsureRoleAccess("Từ chối: Bạn không có quyền quản lý khách hàng thành viên!", "Admin", "Cashier")) return;
        OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
    }

    // 5. Báo cáo Doanh thu (Chỉ Admin - Phân quyền hai lớp)
    private void btnReports_Click(object? sender, EventArgs e)
    {
        if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            ShowFeedback("Từ chối: Bạn không có quyền xem dữ liệu tài chính của siêu thị!", FeedbackKind.Error);
            return;
        }
        OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
    }

    // 6. Quản trị Tài khoản Người dùng (Chỉ Admin)
    private void btnUserManage_Click(object? sender, EventArgs e)
    {
        if (!EnsureRoleAccess("Từ chối: Chỉ quản trị viên (Admin) mới được quản lý tài khoản nhân viên!", "Admin")) return;
        OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
    }

    // Đăng xuất phiên làm việc ngay trong cùng cửa sổ (xác nhận nội tuyến)
    private async void btnLogout_Click(object? sender, EventArgs e)
    {
        if (_currentPage is null)
        {
            ShowLoginScreen();
            return;
        }

        if (await ConfirmInternalAsync("Bạn có chắc chắn muốn đăng xuất phiên làm việc?"))
        {
            ShowLoginScreen();
        }
    }

    internal static void Report(Control from, string message, FeedbackKind kind = FeedbackKind.Info)
    {
        var window = FindWorkspace(from);
        if (window?._currentPage == from && window._confirmation is null)
        {
            var resolvedKind = kind == FeedbackKind.Info ? InferKind(message) : kind;
            window.ShowFeedback(message, resolvedKind);
        }
    }

    internal static Task<bool> ConfirmAsync(Control from, string question)
    {
        var window = FindWorkspace(from);
        if (window?._currentPage != from || window._confirmation is not null)
        {
            return Task.FromResult(false);
        }

        return window.ConfirmInternalAsync(question);
    }

    private Task<bool> ConfirmInternalAsync(string question)
    {
        if (_confirmation is not null) return Task.FromResult(false);

        _confirmation = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var answer = _confirmation.Task;
        if (_currentPage is not null) _currentPage.Enabled = false;
        panelSidebar.Enabled = false;
        ShowFeedback(question, FeedbackKind.Confirm);
        btnDismiss.Focus();
        return answer;
    }

    internal static Task<bool> OpenInlineAsync(Control from, Control next)
    {
        var window = FindWorkspace(from);
        if (window?._currentPage != from || window._parentPage is not null)
        {
            return Task.FromResult(false);
        }

        Task<bool> result;
        using (UiTheme.FreezeRedraw(window))
        {
            window.ResolveConfirmation(false);
            window._parentPage = from;
            window._pageResult = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            result = window._pageResult.Task;
            window.panelSidebar.Enabled = false;
            window.btnLogout.Enabled = false;
            window.btnBack.Visible = true;
            try
            {
                window.AcceptButton = null;
                window.btnBack.Focus();
                from.Hide();
                window.panelMainContent.Controls.Remove(from);
                window.DisplayInline(next);
            }
            catch
            {
                window.ReturnToParentCore(false);
                throw;
            }
        }
        return result;
    }

    internal static void CompleteInline(Control from, bool saved)
    {
        var window = FindWorkspace(from);
        if (window?._currentPage == from) window.ReturnToParent(saved);
    }

    internal static void SetInlineBusy(Control from, bool busy)
    {
        var window = FindWorkspace(from);
        if (window?._currentPage == from) window.btnBack.Enabled = !busy;
    }

    private void DisplayInline(Control page)
    {
        _currentPage = page;
        page.Hide();
        panelMainContent.SuspendLayout();
        page.SuspendLayout();
        try
        {
            if (page is Form form)
            {
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
            }

            page.MinimumSize = Size.Empty;
            page.Dock = DockStyle.Fill;
            panelMainContent.Controls.Add(page);
        }
        finally
        {
            page.ResumeLayout(false);
            panelMainContent.ResumeLayout(false);
        }

        page.Show();
        page.BringToFront();
        lblTitle.Text = _parentPage is null
            ? _rootTitle
            : (string.IsNullOrWhiteSpace(page.Text) ? _rootTitle : page.Text.ToUpperInvariant());
        AcceptButton = page switch
        {
            Form embedded => embedded.AcceptButton,
            ManagementEditor editor => editor.SaveButton,
            _ => null
        };
    }

    private void ReturnToParent(bool saved)
    {
        using (UiTheme.FreezeRedraw(this))
        {
            ReturnToParentCore(saved);
        }
    }

    private void ReturnToParentCore(bool saved)
    {
        if (_parentPage is not { } page || _pageResult is not { } result) return;

        ResolveConfirmation(false);
        AcceptButton = null;
        _currentPage?.Hide();
        if (_currentPage is not null && _currentPage != page)
        {
            panelMainContent.Controls.Remove(_currentPage);
        }
        _parentPage = null;
        _pageResult = null;
        panelSidebar.Enabled = true;
        btnLogout.Enabled = true;
        btnBack.Visible = false;
        btnBack.Enabled = true;
        DisplayInline(page);
        result.TrySetResult(saved);
    }

    private static FeedbackKind InferKind(string message)
    {
        var lower = message.ToLowerInvariant();
        if (lower.Contains("thành công")) return FeedbackKind.Success;
        if (lower.Contains("lỗi") || lower.Contains("thất bại") || lower.Contains("từ chối") || lower.Contains("không thể"))
            return FeedbackKind.Error;
        if (lower.Contains("vui lòng") || lower.Contains("cảnh báo") || lower.Contains("không tìm thấy") || lower.Contains("chưa đủ") || lower.Contains("trống"))
            return FeedbackKind.Warning;
        return FeedbackKind.Info;
    }

    private void ShowFeedback(string message, FeedbackKind kind)
    {
        bool isQuestion = kind == FeedbackKind.Confirm;
        feedbackText.Text = message;
        btnConfirm.Visible = isQuestion;
        btnDismiss.Text = isQuestion ? "Bỏ qua" : "Đóng";

        switch (kind)
        {
            case FeedbackKind.Success:
                feedback.BackColor = UiTheme.PrimarySoft;
                feedbackText.ForeColor = UiTheme.PrimaryPressed;
                break;
            case FeedbackKind.Error:
                feedback.BackColor = UiTheme.DangerSoft;
                feedbackText.ForeColor = UiTheme.DangerHover;
                break;
            case FeedbackKind.Warning:
            case FeedbackKind.Confirm:
                feedback.BackColor = UiTheme.AmberSoft;
                feedbackText.ForeColor = UiTheme.Amber;
                break;
            default:
                feedback.BackColor = UiTheme.InfoSoft;
                feedbackText.ForeColor = UiTheme.TextPrimary;
                break;
        }

        feedback.Visible = true;
    }

    private void ResolveConfirmation(bool accepted)
    {
        var pending = _confirmation;
        _confirmation = null;
        feedback.Visible = false;
        if (pending is not null)
        {
            if (_currentPage is not null) _currentPage.Enabled = true;
            if (_parentPage is null) panelSidebar.Enabled = true;
        }
        pending?.TrySetResult(accepted);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ResolveConfirmation(false);
        _pageResult?.TrySetResult(false);
        _parentPage?.Dispose();
        base.OnFormClosed(e);
    }

    private static FormMainShell? FindWorkspace(Control control)
    {
        for (Control? parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is FormMainShell workspace) return workspace;
        }
        return null;
    }
}
