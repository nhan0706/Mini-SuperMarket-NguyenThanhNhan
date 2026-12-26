/*
 * Họ tên sinh viên: Nguyễn Thành Nhân
 * Mã sinh viên: 2124110299
 * Lớp học phần: CCQ2411G
 * Mô tả: Tiết 4 - Mô phỏng trừ kho kết hợp MySqlTransaction và kiểm chứng Rollback (ACID)
 */
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai4_MoPhongTransaction_Rollback
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== TIẾT 4: THỬ NGHIỆM ĐIỀU KHIỂN MYSQLTRANSACTION (ROLLBACK ACID) ===");

        using var connection = new MySqlConnection(connString);
        connection.Open();

        int stockBefore = ReadStock(connection, 1);
        Console.WriteLine($"-> Tồn kho SP ID=1 TRƯỚC giao dịch: {stockBefore}");

        // 1. Khởi tạo Transaction trên kết nối đã mở
        using var transaction = connection.BeginTransaction();
        try
        {
            Console.WriteLine("-> Bắt đầu phiên giao dịch...");

            // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
            const string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
            using (var cmd1 = new MySqlCommand(sqlStep1, connection, transaction))
            {
                cmd1.Parameters.Add("@Qty", MySqlDbType.Int32).Value = 5;
                cmd1.Parameters.Add("@Id", MySqlDbType.Int32).Value = 1;
                int rows = cmd1.ExecuteNonQuery();
                Console.WriteLine($"-> Bước 1: Đã trừ tạm 5 đơn vị tồn kho SP 1 (Số dòng tác động: {rows}).");
            }

            // 3. Thao tác 2: Giả lập mặt hàng thứ 2 hết tồn kho để kích hoạt ngoại lệ
            Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");
            bool isInventoryShortage = true;
            if (isInventoryShortage)
            {
                throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
            }

            // 4. Chỉ Commit khi toàn bộ thao tác thành công
            transaction.Commit();
            Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
        }
        catch (Exception ex)
        {
            // 5. Khi bắt được lỗi -> Lập tức Rollback để khôi phục nguyên trạng
            Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
            try
            {
                transaction.Rollback();
                Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP 1 không bị trừ!");
            }
            catch (Exception rollbackEx)
            {
                Console.WriteLine($"[LỖI NGHIÊM TRỌNG KHI ROLLBACK]: {rollbackEx.Message}");
            }
        }

        int stockAfter = ReadStock(connection, 1);
        Console.WriteLine($"-> Tồn kho SP ID=1 SAU Rollback: {stockAfter} (Khớp ban đầu: {stockBefore == stockAfter})");
    }

    private static int ReadStock(MySqlConnection connection, int productId)
    {
        using var cmd = new MySqlCommand("SELECT StockQuantity FROM Products WHERE ProductId = @Id", connection);
        cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = productId;
        object? result = cmd.ExecuteScalar();
        return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
    }
}
