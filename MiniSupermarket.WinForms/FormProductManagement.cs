namespace MiniSupermarket.WinForms;

internal sealed class FormProductManagement : ManagementListForm<ProductRow>
{
    internal FormProductManagement() : base("Sản phẩm và tồn kho", keyword => $"products?keyword={keyword}", "Tên hoặc mã vạch")
    {
        AddColumn(nameof(ProductRow.ProductId), "Mã SP", 65);
        AddColumn(nameof(ProductRow.Barcode), "Mã vạch", 120);
        AddColumn(nameof(ProductRow.ProductName), "Sản phẩm", 165);
        AddColumn(nameof(ProductRow.CategoryId), "Mã nhóm", 75);
        AddColumn(nameof(ProductRow.Price), "Giá bán", 90, "N2");
        AddColumn(nameof(ProductRow.StockQuantity), "Tồn kho", 60);

        if (SessionManager.CurrentRole == "Admin")
        {
            AddAction("Thêm", () => EditAsync(null));
            AddAction("Sửa", async () => { if (Selected() is { } item) await EditAsync(item); });
            AddAction("Xóa", DeleteAsync);
        }
        if (SessionManager.CurrentRole is "Admin" or "Warehouse")
        {
            AddAction("Điều chỉnh tồn", AdjustAsync);
        }
    }

    private async Task EditAsync(ProductRow? item)
    {
        var categories = await ApiClientService.ReadAsync<List<CategoryDto>>("categories");
        if (categories.Count == 0) throw new InvalidOperationException("Cần tạo nhóm hàng trước khi thêm sản phẩm.");

        using var editor = new ManagementEditor(item is null ? "Thêm sản phẩm" : "Sửa sản phẩm");
        var name = editor.AddField("Tên sản phẩm", new TextBox { MaxLength = 150, Text = item?.ProductName ?? "" });
        var barcode = editor.AddField("Mã vạch", new TextBox { MaxLength = 50, Text = item?.Barcode ?? "" });
        var category = editor.AddField("Nhóm hàng", new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(CategoryDto.CategoryName), DataSource = categories
        });
        if (item is not null) category.SelectedItem = categories.Find(entry => entry.CategoryId == item.CategoryId);
        var price = editor.AddField("Giá bán (₫)", PriceInput(item?.Price ?? 0));
        var stock = new NumericUpDown { Maximum = int.MaxValue, ThousandsSeparator = true };
        if (item is null) editor.AddField("Tồn kho ban đầu", stock);

        editor.ConfigureSave(() =>
        {
            if (category.SelectedItem is not CategoryDto selectedCategory)
                throw new InvalidOperationException("Vui lòng chọn nhóm hàng.");
            var body = new
            {
                productName = name.Text.Trim(), barcode = barcode.Text.Trim(), selectedCategory.CategoryId,
                price = price.Value, stockQuantity = (int)stock.Value
            };
            return item is null
                ? ApiClientService.WriteAsync(HttpMethod.Post, "products", body)
                : ApiClientService.WriteAsync(HttpMethod.Put, $"products/{item.ProductId}", body);
        });
        if (await Form1.OpenInlineAsync(this, editor)) await ReloadAsync();
    }

    private async Task AdjustAsync()
    {
        if (Selected() is not { } item) return;
        using var editor = new ManagementEditor($"Điều chỉnh tồn kho · {item.ProductName}");
        var delta = editor.AddField("Số lượng tăng (+) / giảm (−)", new NumericUpDown
        {
            Minimum = -1000000, Maximum = 1000000, ThousandsSeparator = true
        });
        editor.ConfigureSave(() => ApiClientService.WriteAsync(HttpMethod.Post,
            $"products/{item.ProductId}/stock", new { delta = (int)delta.Value }));
        if (await Form1.OpenInlineAsync(this, editor)) await ReloadAsync();
    }

    private async Task DeleteAsync()
    {
        if (Selected() is not { } item || !await Form1.ConfirmAsync(this, $"Xóa sản phẩm {item.ProductName}?")) return;

        await ApiClientService.WriteAsync(HttpMethod.Delete, $"products/{item.ProductId}");
        await ReloadAsync();
    }

    private static NumericUpDown PriceInput(decimal value) =>
        new() { DecimalPlaces = 2, Maximum = 9999999999999999.99m, ThousandsSeparator = true, Value = value };
}
