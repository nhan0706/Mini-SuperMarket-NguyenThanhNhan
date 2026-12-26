/*
 * Họ tên sinh viên: Nguyễn Thành Nhân
 * Mã sinh viên: 2124110299
 * Lớp học phần: CCQ2411G
 * Mô tả: Tiết 1 - Bài 1: Đếm tổng số mặt hàng bằng ExecuteScalar() (ADO.NET thuần trên MySQL)
 */
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai1_DemSanPham_Scalar
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== BÀI 1: ĐẾM TỔNG SỐ MẶT HÀNG (ExecuteScalar) ===");

        // Khối using đảm bảo kết nối luôn tự đóng (Close/Dispose) kể cả khi phát sinh lỗi
        using var connection = new MySqlConnection(connString);
        try
        {
            const string query = "SELECT COUNT(*) FROM Products";

            using var command = new MySqlCommand(query, connection);
            connection.Open(); // Bắt buộc mở kết nối trước khi thực thi
            Console.WriteLine("-> Đã kết nối MySQL (MiniSupermarketDb).");

            // ExecuteScalar chỉ lấy ô đầu tiên (dòng 1, cột 1) và trả về object?
            object? result = command.ExecuteScalar();
            int totalCount = (result == null || result == DBNull.Value)
                ? 0
                : Convert.ToInt32(result);

            Console.WriteLine($"-> Tổng số mặt hàng trong kho: {totalCount} sản phẩm.");
        }
        catch (MySqlException ex)
        {
            Console.WriteLine($"[LỖI SQL]: Kiểm tra dịch vụ MySQL (XAMPP) / DB / bảng Products. Chi tiết: {ex.Message}");
        }
    }
}
