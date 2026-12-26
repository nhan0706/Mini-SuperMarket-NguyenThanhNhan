/*
 * Họ tên sinh viên: Nguyễn Thành Nhân
 * Mã sinh viên: 2124110299
 * Lớp học phần: CCQ2411G
 * Mô tả: Tiết 1 - Bài 3: Duyệt danh sách sản phẩm bằng MySqlDataReader (Forward-Only, Read-Only)
 */
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai3_DocDanhSach_DataReader
{
    public static void Run(string connString)
    {
        Console.WriteLine("=== BÀI 3: DUYỆT DANH SÁCH SẢN PHẨM (MySqlDataReader) ===");

        using var connection = new MySqlConnection(connString);
        try
        {
            const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                   FROM Products
                                   ORDER BY ProductId ASC";

            using var command = new MySqlCommand(query, connection);
            connection.Open();

            // MySqlDataReader yêu cầu connection giữ mở trong suốt quá trình đọc
            using var reader = command.ExecuteReader();
            Console.WriteLine(new string('-', 98));
            Console.WriteLine($"{"MÃ SP",-6} | {"MÃ VẠCH",-14} | {"TÊN SẢN PHẨM",-44} | {"ĐƠN GIÁ",12} | {"TỒN",6}");
            Console.WriteLine(new string('-', 98));

            int count = 0;
            while (reader.Read()) // Tiến từng dòng một chiều từ đầu đến cuối
            {
                count++;
                int id = reader.GetInt32(reader.GetOrdinal("ProductId"));
                string barcode = reader["Barcode"] == DBNull.Value ? "" : reader["Barcode"].ToString()!;
                string name = reader["ProductName"] == DBNull.Value ? "" : reader["ProductName"].ToString()!;
                decimal price = reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]);
                int stock = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"]);

                Console.WriteLine($"{id,-6} | {barcode,-14} | {name,-44} | {price,12:N0} | {stock,6}");
            }

            Console.WriteLine(new string('-', 98));
            Console.WriteLine($"-> Đã đọc thành công {count} mặt hàng.");
        }
        catch (MySqlException ex)
        {
            Console.WriteLine($"[LỖI SQL]: {ex.Message}");
        }
    }
}
