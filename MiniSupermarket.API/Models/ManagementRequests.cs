using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class ProductChanges
{
    [Required(ErrorMessage = "Vui lòng nhập mã vạch!"), StringLength(50)]
    public string Barcode { get; init; } = "";

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm!"), StringLength(150)]
    public string ProductName { get; init; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhóm hàng!")]
    public int CategoryId { get; init; }

    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Giá bán phải từ 0 đến 9.999.999.999.999.999,99!")]
    public decimal Price { get; init; }
}

public sealed class StockChange
{
    [Range(-1000000, 1000000, ErrorMessage = "Mỗi lần điều chỉnh tối đa 1.000.000 đơn vị!")]
    public int Delta { get; init; }
}

public sealed class CreateUserRequest
{
    [Required, RegularExpression("^[a-zA-Z0-9_.-]{3,50}$", ErrorMessage = "Tên đăng nhập phải chứa 3–50 chữ cái, chữ số hoặc dấu . _ -!")]
    public string Username { get; init; } = "";

    [Required, StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
    public string FullName { get; init; } = "";

    [Required, RegularExpression("^(Admin|Cashier|Warehouse)$", ErrorMessage = "Vai trò không hợp lệ!")]
    public string Role { get; init; } = "";

    [Required, StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 đến 100 ký tự!"), DataType(DataType.Password)]
    public string Password { get; init; } = "";

    public bool IsActive { get; init; } = true;
}

public sealed class UpdateUserRequest
{
    [Required, StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
    public string FullName { get; init; } = "";

    [Required, RegularExpression("^(Admin|Cashier|Warehouse)$", ErrorMessage = "Vai trò không hợp lệ!")]
    public string Role { get; init; } = "";

    public required bool IsActive { get; init; }

    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 đến 100 ký tự!"), DataType(DataType.Password)]
    public string? Password { get; init; }
}

public sealed record CheckoutLine
{
    [Range(1, int.MaxValue, ErrorMessage = "Mã sản phẩm không hợp lệ!")]
    public int ProductId { get; init; }

    [Range(1, 10000, ErrorMessage = "Số lượng mua phải từ 1 đến 10.000!")]
    public int Quantity { get; init; }
}

public sealed class CheckoutRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn khách hàng!")]
    public int CustomerId { get; init; }

    [Required, MinLength(1, ErrorMessage = "Hóa đơn cần ít nhất một sản phẩm!"), MaxLength(100)]
    public CheckoutLine[] Lines { get; init; } = [];

    public Guid? RequestId { get; init; }
}
