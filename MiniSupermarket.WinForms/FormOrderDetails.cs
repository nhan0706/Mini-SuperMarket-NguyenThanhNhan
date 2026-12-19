namespace MiniSupermarket.WinForms;

internal sealed class FormOrderDetails : ManagementListForm<OrderDetailRow>
{
    internal FormOrderDetails(OrderRow? order = null) : base(
        order is null ? "Chi tiết hóa đơn" : $"Chi tiết · {order.OrderCode}",
        _ => order is null ? "order-details" : $"order-details?orderId={order.OrderId}", searchLabel: null)
    {
        AddColumn(nameof(OrderDetailRow.OrderDetailId), "Mã chi tiết", 105);
        AddColumn(nameof(OrderDetailRow.OrderId), "ID hóa đơn", 105);
        AddColumn(nameof(OrderDetailRow.ProductId), "Mã sản phẩm", 105);
        AddColumn(nameof(OrderDetailRow.Quantity), "Số lượng", 70);
        AddColumn(nameof(OrderDetailRow.UnitPrice), "Đơn giá (₫)", 85, "N2");
        AddColumn(nameof(OrderDetailRow.LineTotal), "Thành tiền (₫)", 95, "N2");
    }
}
