using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string connString = Environment.GetEnvironmentVariable("ConnectionStrings__Supermarket")
    ?? "Server=127.0.0.1;Port=3306;Database=MiniSupermarketDb;User ID=root;Password=;";

// Hỗ trợ truyền tham số dòng lệnh (ví dụ: dotnet run -- 1 / 3 / 4) để kiểm thử nhanh
if (args.Length > 0)
{
    RunChoice(args[0].Trim(), connString);
    return;
}

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - BUỔI 5 (TIẾT 1 & TIẾT 4) ---");
    Console.WriteLine("1. Bài 1: Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2: Cập nhật tồn kho (ExecuteNonQuery + MySqlParameter)");
    Console.WriteLine("3. Bài 3: Đọc danh sách sản phẩm (MySqlDataReader)");
    Console.WriteLine("4. Tiết 4: Mô phỏng trừ kho & kiểm chứng Rollback (MySqlTransaction)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    string? choice = Console.ReadLine()?.Trim();
    if (choice == "0" || choice is null) return;
    RunChoice(choice, connString);
}

static void RunChoice(string choice, string connString)
{
    switch (choice)
    {
        case "1":
            Bai1_DemSanPham_Scalar.Run(connString);
            break;
        case "2":
            Bai2_CapNhatTonKho_NonQuery.Run(connString);
            break;
        case "3":
            Bai3_DocDanhSach_DataReader.Run(connString);
            break;
        case "4":
            Bai4_MoPhongTransaction_Rollback.Run(connString);
            break;
        default:
            Console.WriteLine("Lựa chọn không hợp lệ.");
            break;
    }
}
