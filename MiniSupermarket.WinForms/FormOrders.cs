namespace MiniSupermarket.WinForms;

internal sealed class FormOrders : ManagementListForm<OrderRow>
{
    internal FormOrders() : base("Hóa đơn bán hàng", keyword => $"orders?keyword={keyword}", "Mã, khách hoặc thu ngân")
    {
        AddColumn(nameof(OrderRow.OrderId), "ID", 50);
        AddColumn(nameof(OrderRow.OrderCode), "Mã hóa đơn", 170);
        AddColumn(nameof(OrderRow.CreatedDate), "Ngày lập", 115, "dd/MM/yyyy HH:mm");
        AddColumn(nameof(OrderRow.CustomerId), "Mã KH", 65);
        AddColumn(nameof(OrderRow.CashierUsername), "Thu ngân", 90);
        AddColumn(nameof(OrderRow.TotalItems), "Số lượng", 70);
        AddColumn(nameof(OrderRow.FinalAmount), "Tổng tiền (₫)", 95, "N2");
        AddColumn(nameof(OrderRow.RewardPoints), "Điểm", 55);

        AddAction("Lập hóa đơn", CreateAsync);
        AddAction("Xem chi tiết", async () =>
        {
            if (Selected() is { } order)
            {
                using var details = new FormOrderDetails(order);
                await FormMainShell.OpenInlineAsync(this, details);
            }
        });
        if (SessionManager.CurrentRole == "Admin") AddAction("Hủy hóa đơn", CancelAsync);
    }

    private async Task CreateAsync()
    {
        var customers = await ApiClientService.ReadAsync<List<CustomerDto>>("customers");
        var products = await ApiClientService.ReadAsync<List<ProductRow>>("products");
        if (customers.Count == 0 || products.All(item => item.StockQuantity == 0))
        {
            throw new InvalidOperationException("Cần ít nhất một khách hàng và một sản phẩm còn hàng để lập hóa đơn.");
        }

        using var checkout = new FormCheckout(customers, products.Where(item => item.StockQuantity > 0).ToList());
        if (await FormMainShell.OpenInlineAsync(this, checkout)) await ReloadAsync();
    }

    private async Task CancelAsync()
    {
        if (Selected() is not { } item) return;
        var message = $"Hủy và xóa hóa đơn {item.OrderCode} cùng các dòng chi tiết, hoàn tồn kho và thu hồi điểm thưởng?";
        if (!await FormMainShell.ConfirmAsync(this, message)) return;

        // Gọi API ADO.NET Transaction (DELETE /api/checkout/cancel/{orderId}) hoàn kho & khấu trừ điểm
        await ApiClientService.WriteAsync(HttpMethod.Delete, $"checkout/cancel/{item.OrderId}");
        FormMainShell.Report(this, $"Đã hủy thành công hóa đơn {item.OrderCode} và hoàn trả tồn kho.", FeedbackKind.Success);
        await ReloadAsync();
    }
}
