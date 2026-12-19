#nullable enable
using System.Net.Http;

namespace MiniSupermarket.WinForms;

public partial class FormLogin : Form
{
    internal event EventHandler? SignedIn;

    public FormLogin()
    {
        InitializeComponent();
        txtUser.TextChanged += (_, _) => lblError.Visible = false;
        txtPass.TextChanged += (_, _) => lblError.Visible = false;
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        var username = txtUser.Text.Trim();
        var password = txtPass.Text;
        if (username.Length == 0 || password.Length == 0)
        {
            ShowError("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
            if (username.Length == 0) txtUser.Focus();
            else txtPass.Focus();
            return;
        }

        lblError.Visible = false;
        btnLogin.Enabled = false;
        btnLogin.Text = "Đang xác thực...";
        UseWaitCursor = true;
        try
        {
            if (await ApiClientService.LoginAsync(username, password))
            {
                if (!IsDisposed)
                {
                    SignedIn?.Invoke(this, EventArgs.Empty);
                }
            }
            else
            {
                ShowError("Sai tên đăng nhập hoặc mật khẩu. Vui lòng kiểm tra lại.");
                txtPass.Clear();
                txtPass.Focus();
            }
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
        {
            ShowError($"Không thể kết nối máy chủ đăng nhập: {error.Message}");
        }
        finally
        {
            if (!IsDisposed)
            {
                UseWaitCursor = false;
                btnLogin.Enabled = true;
                btnLogin.Text = "Đăng nhập vào hệ thống";
            }
        }
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }
}
