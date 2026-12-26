/*
 * Họ tên sinh viên: Nguyễn Thành Nhân
 * Mã sinh viên: 2124110299
 * Lớp học phần: CCQ2411G
 * Mô tả: Các lớp DTO phục vụ nghiệp vụ thanh toán giỏ hàng POS bằng ADO.NET Transaction (Buổi 5 - Tiết 5)
 */
namespace MiniSupermarket.API.Models;

public sealed class CartItemCheckoutDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed class CheckoutRequestDto
{
    public string CashierUsername { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public List<CartItemCheckoutDto> Items { get; set; } = new();
}
