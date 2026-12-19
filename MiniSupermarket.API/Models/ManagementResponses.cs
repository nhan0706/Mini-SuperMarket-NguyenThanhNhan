namespace MiniSupermarket.API.Models;

public sealed record UserView(int UserId, string Username, string FullName, string Role, bool IsActive);

public sealed record QuickReportResponse(
    DateTime ReportDate,
    int TotalOrders,
    decimal TotalRevenue,
    string BestSellerName,
    int BestSellerQuantity,
    IReadOnlyList<Order> Orders);
