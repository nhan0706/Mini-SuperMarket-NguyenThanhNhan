using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public class OrderDetail
{
    public int OrderDetailId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Mã hóa đơn không hợp lệ!")]
    public int OrderId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn sản phẩm hợp lệ!")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Số lượng mua tối thiểu là 1!")]
    public int Quantity { get; set; }

    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }

    [Precision(18, 2)]
    public decimal LineTotal { get; set; }
}
