namespace MiniSupermarket.WinForms;

internal sealed class FormUserManagement : ManagementListForm<UserRow>
{
    internal FormUserManagement() : base("Tài khoản nhân viên", keyword => $"users?keyword={keyword}", "Tên hoặc tài khoản")
    {
        AddColumn(nameof(UserRow.UserId), "Mã NV", 60);
        AddColumn(nameof(UserRow.Username), "Tài khoản");
        AddColumn(nameof(UserRow.FullName), "Họ tên", 160);
        AddColumn(nameof(UserRow.Role), "Vai trò", 80);
        AddColumn(nameof(UserRow.IsActive), "Trạng thái", 80);
        Grid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex >= 0 && Grid.Columns[e.ColumnIndex].DataPropertyName == nameof(UserRow.IsActive) &&
                e.Value is bool active)
            {
                e.Value = active ? "● Hoạt động" : "● Đã khóa";
                if (e.CellStyle is not null)
                {
                    e.CellStyle.ForeColor = active ? UiTheme.Primary : UiTheme.Danger;
                    e.CellStyle.Font = UiTheme.FontSemiBold(9.25F);
                }
                e.FormattingApplied = true;
            }
        };
        AddAction("Thêm", () => EditAsync(null));
        AddAction("Sửa", async () => { if (Selected() is { } item) await EditAsync(item); });
        AddAction("Xóa", DeleteAsync);
    }

    private async Task EditAsync(UserRow? item)
    {
        using var editor = new ManagementEditor(item is null ? "Thêm tài khoản" : "Sửa tài khoản");
        var username = editor.AddField("Tên đăng nhập", new TextBox
        {
            MaxLength = 50, Text = item?.Username ?? "", ReadOnly = item is not null
        });
        var name = editor.AddField("Họ tên", new TextBox { Text = item?.FullName ?? "", MaxLength = 100 });
        var role = editor.AddField("Vai trò", new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, DataSource = new[] { "Cashier", "Warehouse", "Admin" }
        });
        if (item is not null) role.SelectedItem = item.Role;
        var active = editor.AddField("Trạng thái", new CheckBox
        {
            Text = "Hoạt động", AutoSize = true, Checked = item?.IsActive ?? true
        });
        var password = editor.AddField(item is null ? "Mật khẩu" : "Mật khẩu mới", new TextBox
        {
            UseSystemPasswordChar = true, MaxLength = 100, PlaceholderText = item is null ? "" : "Để trống để giữ mật khẩu cũ"
        });

        editor.ConfigureSave(() =>
        {
            var body = new
            {
                username = username.Text.Trim(), fullName = name.Text.Trim(), role = role.Text,
                isActive = active.Checked, password = item is not null && password.Text.Length == 0 ? null : password.Text
            };
            return item is null
                ? ApiClientService.WriteAsync(HttpMethod.Post, "users", body)
                : ApiClientService.WriteAsync(HttpMethod.Put, $"users/{item.UserId}", body);
        });
        if (await FormMainShell.OpenInlineAsync(this, editor)) await ReloadAsync();
    }

    private async Task DeleteAsync()
    {
        if (Selected() is not { } item || !await FormMainShell.ConfirmAsync(this, $"Xóa tài khoản {item.Username}?")) return;

        await ApiClientService.WriteAsync(HttpMethod.Delete, $"users/{item.UserId}");
        await ReloadAsync();
    }
}
