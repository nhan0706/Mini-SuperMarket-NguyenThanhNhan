using System.Net.Http;

namespace MiniSupermarket.WinForms;

public partial class FormLogin : Form
{
    internal event EventHandler? SignedIn;

    public FormLogin()
    {
        InitializeComponent();
        Text = "Đăng nhập";
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        var username = txtUser.Text.Trim();
        var password = txtPass.Text;
        if (username.Length == 0 || password.Length == 0)
        {
            Form1.Report(this, "Vui lòng nhập đầy đủ tài khoản và mật khẩu.");
            return;
        }

        btnLogin.Enabled = false;
        try
        {
            if (await ApiClientService.LoginAsync(username, password))
            {
                if (!IsDisposed) SignedIn?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Form1.Report(this, "Sai tài khoản hoặc mật khẩu.");
            }
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
        {
            Form1.Report(this, $"Không thể đăng nhập. {error.Message}");
        }
        finally
        {
            if (!IsDisposed) btnLogin.Enabled = true;
        }
    }
}
