namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Nhóm hàng hóa trong siêu thị mini
    public class Category
    {
        // Mã định danh nhóm hàng (Khóa chính)
        public int CategoryId { get; set; }
        // Tên nhóm hàng (Bắt buộc, không được để trống)
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Tên nhóm hàng không được để trống!")]
        [System.ComponentModel.DataAnnotations.StringLength(100, ErrorMessage = "Tên nhóm hàng không vượt quá 100 ký tự!")]
        public string CategoryName { get; set; } = string.Empty;
        // Mô tả chi tiết về nhóm hàng (Có thể để trống)
        [System.ComponentModel.DataAnnotations.StringLength(255, ErrorMessage = "Mô tả nhóm hàng không vượt quá 255 ký tự!")]
        public string? Description { get; set; }
    }
}
