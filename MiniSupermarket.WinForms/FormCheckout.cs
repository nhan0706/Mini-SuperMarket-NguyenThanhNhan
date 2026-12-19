using System.ComponentModel;

namespace MiniSupermarket.WinForms;

internal sealed class FormCheckout : UserControl
{
    private sealed record BasketLine(int ProductId, string ProductName, int Quantity, decimal UnitPrice)
    {
        public decimal Amount => Quantity * UnitPrice;
    }

    private readonly Guid requestId = Guid.NewGuid();
    private readonly BindingList<BasketLine> basket = new();
    private readonly ComboBox customer;
    private readonly ComboBox product;
    private readonly NumericUpDown quantity = new() { Minimum = 1, Maximum = 10000, Value = 1, Width = 75 };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true, MultiSelect = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AccessibleName = "Các mặt hàng trong hóa đơn"
    };
    private readonly Label total = new() { AutoSize = true, Margin = new Padding(12, 10, 3, 3) };
    private readonly TableLayoutPanel layout = new()
    {
        Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(16)
    };

    internal FormCheckout(List<CustomerDto> customers, List<ProductRow> products)
    {
        Text = "Lập hóa đơn bán hàng";
        AutoScaleMode = AutoScaleMode.Font;
        Font = UiTheme.FontBody();
        BackColor = UiTheme.CanvasBg;
        ClientSize = new Size(850, 490);
        MinimumSize = new Size(720, 380);
        UiTheme.StyleGrid(grid);
        UiTheme.StyleNumeric(quantity);

        customer = Selection("Khách hàng", customers.Select(item => new
        {
            item.CustomerId,
            Name = $"{item.CustomerName} · {item.PhoneNumber}"
        }).ToList(), "Name", "CustomerId", 355);
        product = Selection("Sản phẩm", products, nameof(ProductRow.DisplayName), nameof(ProductRow.ProductId), 355);
        quantity.AccessibleName = "Số lượng";

        var customerBar = Bar();
        customerBar.Controls.AddRange([LabelFor("Khách hàng"), customer]);
        var productsBar = Bar();
        productsBar.Controls.AddRange([LabelFor("Sản phẩm"), product, LabelFor("Số lượng"), quantity,
            ButtonFor("Thêm dòng", AddLine), ButtonFor("Bỏ dòng", RemoveLine)]);

        grid.Columns.AddRange(Column(nameof(BasketLine.ProductName), "Sản phẩm", 180),
            Column(nameof(BasketLine.Quantity), "Số lượng", 60),
            Column(nameof(BasketLine.UnitPrice), "Đơn giá (₫)", 85, "N2"),
            Column(nameof(BasketLine.Amount), "Thành tiền (₫)", 85, "N2"));
        grid.DataSource = basket;
        basket.ListChanged += (_, _) => UpdateTotal();
        UpdateTotal();

        var footer = Bar();
        footer.FlowDirection = FlowDirection.RightToLeft;
        var close = ButtonFor("Bỏ qua", () => FormMainShell.CompleteInline(this, false));
        UiTheme.StyleButton(close, ButtonVariant.Ghost);
        var checkout = new Button { Text = "Lưu hóa đơn", MinimumSize = new Size(116, 36), AutoSize = true };
        UiTheme.StyleButton(checkout, ButtonVariant.Primary);
        checkout.Click += async (_, _) => await SaveAsync();
        footer.Controls.AddRange([close, checkout, total]);

        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(customerBar, 0, 0);
        layout.Controls.Add(productsBar, 0, 1);
        layout.Controls.Add(grid, 0, 2);
        layout.Controls.Add(footer, 0, 3);
        Controls.Add(layout);
    }

    private void AddLine()
    {
        if (product.SelectedItem is not ProductRow selected) return;
        var previous = basket.FirstOrDefault(item => item.ProductId == selected.ProductId);
        var count = (int)quantity.Value + (previous?.Quantity ?? 0);
        if (count > Math.Min(selected.StockQuantity, 10000))
        {
            FormMainShell.Report(this, "Số lượng vượt mức tồn kho hiển thị hoặc giới hạn của một hóa đơn.");
            return;
        }

        var line = new BasketLine(selected.ProductId, selected.ProductName, count, selected.Price);
        if (previous is null) basket.Add(line);
        else basket[basket.IndexOf(previous)] = line;
    }

    private void RemoveLine()
    {
        if (grid.CurrentRow?.DataBoundItem is BasketLine line) basket.Remove(line);
    }

    private async Task SaveAsync()
    {
        if (basket.Count == 0 || customer.SelectedValue is not int customerId)
        {
            FormMainShell.Report(this, "Vui lòng chọn khách hàng và thêm sản phẩm.");
            return;
        }

        layout.Enabled = false;
        UseWaitCursor = true;
        FormMainShell.SetInlineBusy(this, true);
        try
        {
            await ApiClientService.WriteAsync(HttpMethod.Post, "orders", new
            {
                customerId, requestId,
                lines = basket.Select(item => new { item.ProductId, item.Quantity }).ToArray()
            });
            FormMainShell.CompleteInline(this, true);
        }
        catch (Exception error)
        {
            FormMainShell.Report(this, error.Message);
        }
        finally
        {
            if (!IsDisposed)
            {
                layout.Enabled = true;
                UseWaitCursor = false;
                FormMainShell.SetInlineBusy(this, false);
            }
        }
    }

    private void UpdateTotal() => total.Text = $"Tạm tính {basket.Sum(item => item.Amount):N2} ₫";

    private static ComboBox Selection(string label, object source, string display, string value, int width) =>
        new()
        {
            AccessibleName = label, DropDownStyle = ComboBoxStyle.DropDownList, Width = width,
            DisplayMember = display, ValueMember = value, DataSource = source
        };

    private static FlowLayoutPanel Bar() => new() { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };

    private static Label LabelFor(string caption) =>
        new() { Text = caption, AutoSize = true, Margin = new Padding(3, 8, 4, 3) };

    private static Button ButtonFor(string text, Action action)
    {
        var button = new Button { Text = text, MinimumSize = new Size(80, 33), AutoSize = true };
        button.Click += (_, _) => action();
        return button;
    }

    private static DataGridViewTextBoxColumn Column(string property, string name, float weight, string? format = null) =>
        new()
        {
            DataPropertyName = property, HeaderText = name, FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? "" }
        };
}
