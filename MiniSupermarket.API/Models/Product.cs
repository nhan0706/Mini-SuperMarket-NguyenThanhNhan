using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Models;

public class Product
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Mã vạch không được để trống!")]
    [StringLength(50, ErrorMessage = "Mã vạch không vượt quá 50 ký tự!")]
    [Unicode(false)]
    public string Barcode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
    [StringLength(150, ErrorMessage = "Tên sản phẩm không vượt quá 150 ký tự!")]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhóm hàng hợp lệ!")]
    public int CategoryId { get; set; }

    [Precision(18, 2)]
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Giá bán phải từ 0 đến 9.999.999.999.999.999,99!")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm!")]
    public int StockQuantity { get; set; }
}
