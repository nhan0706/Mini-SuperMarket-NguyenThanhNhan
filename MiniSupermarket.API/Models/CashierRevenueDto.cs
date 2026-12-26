/*
 * Họ tên sinh viên: Nguyễn Thành Nhân
 * Mã sinh viên: 2124110299
 * Lớp học phần: CCQ2411G
 * Mô tả: Các DTO hứng dữ liệu kết quả thống kê từ Stored Procedure (Buổi 5 - Tiết 3)
 */
namespace MiniSupermarket.API.Models;

public sealed class CashierRevenueDto
{
    public string CashierUsername { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalPointsAwarded { get; set; }
}

public sealed class TopSellingProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int TotalQuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}
