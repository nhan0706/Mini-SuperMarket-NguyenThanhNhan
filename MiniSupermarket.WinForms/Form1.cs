namespace MiniSupermarket.WinForms;

public partial class Form1 : Form
{
    private Control? currentPage;
    private Control? parentPage;
    private Button? selectedModule;
    private TaskCompletionSource<bool>? pageResult;
    private TaskCompletionSource<bool>? confirmation;

    public Form1()
    {
        InitializeComponent();
        btnOpenCategories.Click += (_, _) => Navigate(btnOpenCategories, new FormCategoryManagement());
        btnOpenCustomers.Click += (_, _) => Navigate(btnOpenCustomers, new FormCustomerManagement());
        btnOpenProducts.Click += (_, _) => Navigate(btnOpenProducts, new FormProductManagement());
        btnOpenOrders.Click += (_, _) => Navigate(btnOpenOrders, new FormOrders());
        btnOpenOrderDetails.Click += (_, _) => Navigate(btnOpenOrderDetails, new FormOrderDetails());
        btnOpenUsers.Click += (_, _) => Navigate(btnOpenUsers, new FormUserManagement());
        btnSignOut.Click += (_, _) => SignOut();
        btnBack.Click += (_, _) => ReturnToParent(false);
        btnConfirm.Click += (_, _) => ResolveConfirmation(true);
        btnDismiss.Click += (_, _) => ResolveConfirmation(false);
        pageHost.SizeChanged += (_, _) => PositionLogin();
        SignOut();
    }

    internal static void Report(Control from, string message)
    {
        var window = FindWorkspace(from);
        if (window?.currentPage == from && window.confirmation is null)
        {
            window.ShowFeedback(message, false);
        }
    }

    internal static Task<bool> ConfirmAsync(Control from, string question)
    {
        var window = FindWorkspace(from);
        if (window?.currentPage != from || window.confirmation is not null)
        {
            return Task.FromResult(false);
        }

        window.confirmation = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var answer = window.confirmation.Task;
        from.Enabled = false;
        window.ShowFeedback(question, true);
        window.btnDismiss.Focus();
        return answer;
    }

    internal static Task<bool> OpenInlineAsync(Control from, Control next)
    {
        var window = FindWorkspace(from);
        if (window?.currentPage != from || window.parentPage is not null)
        {
            return Task.FromResult(false);
        }

        window.ResolveConfirmation(false);
        window.parentPage = from;
        window.pageResult = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var result = window.pageResult.Task;
        window.menu.Enabled = false;
        window.btnSignOut.Enabled = false;
        window.btnBack.Visible = true;
        try
        {
            window.AcceptButton = null;
            window.btnBack.Focus();
            from.Hide();
            window.pageHost.Controls.Remove(from);
            window.Display(next);
        }
        catch
        {
            window.ReturnToParent(false);
            throw;
        }
        return result;
    }

    internal static void CompleteInline(Control from, bool saved)
    {
        var window = FindWorkspace(from);
        if (window?.currentPage == from) window.ReturnToParent(saved);
    }

    internal static void SetInlineBusy(Control from, bool busy)
    {
        var window = FindWorkspace(from);
        if (window?.currentPage == from) window.btnBack.Enabled = !busy;
    }

    private void SignOut()
    {
        SessionManager.JwtToken = string.Empty;
        SessionManager.CurrentRole = string.Empty;
        Text = "Đời Sống Xanh";
        menu.Enabled = false;
        btnSignOut.Enabled = false;
        var login = new FormLogin();
        login.SignedIn += (_, _) => ActivateSession();
        Navigate(null, login);
    }

    private void ActivateSession()
    {
        Text = $"Đời Sống Xanh ({SessionManager.CurrentRole})";
        var staffAtCheckout = SessionManager.CurrentRole is "Admin" or "Cashier";
        btnOpenCustomers.Enabled = staffAtCheckout;
        btnOpenOrders.Enabled = staffAtCheckout;
        btnOpenOrderDetails.Enabled = staffAtCheckout;
        btnOpenUsers.Enabled = SessionManager.CurrentRole == "Admin";
        menu.Enabled = true;
        btnSignOut.Enabled = true;
        Navigate(btnOpenCategories, new FormCategoryManagement());
    }

    private void Navigate(Button? module, Control page)
    {
        if (module is not null && module == selectedModule)
        {
            page.Dispose();
            return;
        }

        ResolveConfirmation(false);
        if (selectedModule is not null)
        {
            selectedModule.BackColor = SystemColors.Control;
            selectedModule.ForeColor = SystemColors.ControlText;
            selectedModule.UseVisualStyleBackColor = true;
        }
        selectedModule = module;
        if (module is not null)
        {
            module.UseVisualStyleBackColor = false;
            module.BackColor = SystemColors.Highlight;
            module.ForeColor = SystemColors.HighlightText;
        }

        AcceptButton = null;
        currentPage?.Dispose();
        Display(page);
    }

    private void Display(Control page)
    {
        currentPage = page;
        var fixedLayout = page is FormLogin;
        page.Hide();
        pageHost.SuspendLayout();
        page.SuspendLayout();
        try
        {
            if (page is Form form)
            {
                var designSize = form.ClientSize;
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                if (fixedLayout) form.ClientSize = designSize;
            }

            page.MinimumSize = Size.Empty;
            page.Dock = fixedLayout ? DockStyle.None : DockStyle.Fill;
            pageHost.Controls.Add(page);
        }
        finally
        {
            page.ResumeLayout(false);
            pageHost.ResumeLayout(false);
        }

        page.Show();
        page.BringToFront();
        pageTitle.Text = parentPage is null ? selectedModule?.Text ?? page.Text : page.Text;
        PositionLogin();
        AcceptButton = page switch
        {
            Form embedded => embedded.AcceptButton,
            ManagementEditor editor => editor.SaveButton,
            _ => null
        };
    }

    private void PositionLogin()
    {
        if (currentPage is not FormLogin login) return;
        login.Location = new Point(Math.Max(0, (pageHost.ClientSize.Width - login.Width) / 2),
            Math.Max(0, (pageHost.ClientSize.Height - login.Height) / 3));
    }

    private void ReturnToParent(bool saved)
    {
        if (parentPage is not { } page || pageResult is not { } result) return;

        ResolveConfirmation(false);
        AcceptButton = null;
        currentPage?.Hide();
        if (currentPage is not null && currentPage != page) pageHost.Controls.Remove(currentPage);
        parentPage = null;
        pageResult = null;
        menu.Enabled = true;
        btnSignOut.Enabled = true;
        btnBack.Visible = false;
        btnBack.Enabled = true;
        Display(page);
        result.TrySetResult(saved);
    }

    private void ShowFeedback(string message, bool isQuestion)
    {
        feedbackText.Text = message;
        btnConfirm.Visible = isQuestion;
        btnDismiss.Text = isQuestion ? "Bỏ qua" : "Đóng";
        feedback.Visible = true;
    }

    private void ResolveConfirmation(bool accepted)
    {
        var pending = confirmation;
        confirmation = null;
        feedback.Visible = false;
        if (pending is not null && currentPage is not null) currentPage.Enabled = true;
        pending?.TrySetResult(accepted);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ResolveConfirmation(false);
        pageResult?.TrySetResult(false);
        parentPage?.Dispose();
        base.OnFormClosed(e);
    }

    private static Form1? FindWorkspace(Control control)
    {
        for (Control? parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is Form1 workspace) return workspace;
        }
        return null;
    }
}
