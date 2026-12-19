using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public class User
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Tên tài khoản không được để trống!")]
    [StringLength(50, ErrorMessage = "Tên tài khoản không vượt quá 50 ký tự!")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu không được để trống!")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên không được để trống!")]
    [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vai trò không được để trống!")]
    [StringLength(50, ErrorMessage = "Vai trò không vượt quá 50 ký tự!")]
    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
