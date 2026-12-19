using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Models;

public class Order
{
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Mã hóa đơn không được để trống!")]
    [StringLength(50, ErrorMessage = "Mã hóa đơn không vượt quá 50 ký tự!")]
    [Unicode(false)]
    public string OrderCode { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    [Required(ErrorMessage = "Tên tài khoản thu ngân không được để trống!")]
    [StringLength(50, ErrorMessage = "Tên tài khoản thu ngân không vượt quá 50 ký tự!")]
    public string CashierUsername { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn khách hàng hợp lệ!")]
    public int CustomerId { get; set; }
    public int TotalItems { get; set; }

    [Precision(18, 2)]
    public decimal FinalAmount { get; set; }

    public int RewardPoints { get; set; }
}
