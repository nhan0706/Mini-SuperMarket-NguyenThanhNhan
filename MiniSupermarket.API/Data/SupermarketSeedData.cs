using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

internal static class SupermarketSeedData
{
    internal static void Configure(ModelBuilder modelBuilder)
    {
        // Users - Nhân viên (15 bản ghi mẫu phân quyền Buổi 4, mật khẩu mặc định: 123456)
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "admin01", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEHSowr57+nDZ+6pgJSaKotdmoRs9ERuWgi1OK4PCCBKjLsfrAprUUnbWuHvETtrM2Q==" },
            new User { UserId = 2, Username = "admin02", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAELrIvOa88URiPE9BfHbCIbSexNMlM2/NZHPOHZjp054negOZs6EMi6pXIRRKY7uu8A==" },
            new User { UserId = 3, Username = "cashier01", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEIa9nvFoHAo30U/Hze5C8sQlnwr5V6Qe5X5/I18QKfKfqMP+2WYIZWc/q+2N0qpLwg==" },
            new User { UserId = 4, Username = "cashier02", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEByd5gMBO3WhatWPDfp/AzBZ1ROKcbRhZrUw1HruAcXYHOdJZlPXu4vdr3r9x2o4Ng==" },
            new User { UserId = 5, Username = "cashier03", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEN3p6rDlt9qMK5vSJrAqmU0ut8edpDPHDYJZqTaBsayv329fgFCsNwZVhxptOYiMkw==" },
            new User { UserId = 6, Username = "cashier04", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEIPHMaSwY8Z599HRevBNfYmUelb04RhNOS91TLx+M7QDvaTEAak8WHE2xpgr4uB9+w==" },
            new User { UserId = 7, Username = "cashier05", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEPk8HJ0YnzP1rCJh+UBQlzvPlFPp3+u+JGsxCG2M7ZbhaaRI5OFWy2FtW1oW5rhokA==" },
            new User { UserId = 8, Username = "ware01", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEAhEIApwC6JhxSJqrOd2DIb70eaaTL5mbSitG8v6X8exI7IxGrjP2OwLhjv5ysI9OQ==" },
            new User { UserId = 9, Username = "ware02", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEPmBuKjGlJlIHnmX8N7XCRJcdrNZivZMBthcjPUoGsrGDBPACw7CcyJ37cCYtMGccw==" },
            new User { UserId = 10, Username = "ware03", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEOWJnHBuGEodPEh+FCcs1wv+u1E8df1SxivLdcjuhHSKOnVIlwNRKIM1dQ0O6yhxqA==" },
            new User { UserId = 11, Username = "ware04", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEFGXyp5leR/4EbgeeC7z13/EmNC96Qrzi50mR96C1rGMQPmJ+fC4CbZEeLJFVcPcAQ==" },
            new User { UserId = 12, Username = "admin_backup", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEGQFZzJy9TQgJH1bULWD3tRisv+/SBqW0DTv62W4vaL5fl5B8n2tEJ/bA0AAReqBCg==" },
            new User { UserId = 13, Username = "cashier06", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEAajZl01HCn4c3co7uK5Ty3S9GEANpyyMqiIb0XTCzSYGa6MVT3NSFv85Mhvd3abqw==" },
            new User { UserId = 14, Username = "ware05", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEK6NofzpCzEhTT1Ec3n8LY8vbr+xedCWEvMQsRkZrxqMunPCl6mCtfXlMnzCa7h3YA==" },
            new User { UserId = 15, Username = "supervisor", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEOhvyqZmyU8Yr2HQdpGi/KHWHQ1eKNvfZdM9prDvSVcdzv7+7Wu4ho/Bo7QZmSfMtg==" });

        // Categories - Nhóm hàng (15 bản ghi mẫu theo chủ đề Đời Sống Xanh)
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau lá, củ quả canh tác hữu cơ đạt chuẩn" },
            new Category { CategoryId = 2, CategoryName = "Trái cây sạch theo mùa", Description = "Trái cây tươi canh tác an toàn, không dư lượng" },
            new Category { CategoryId = 3, CategoryName = "Ngũ cốc & Hạt dinh dưỡng", Description = "Gạo lứt, yến mạch và các loại hạt hữu cơ" },
            new Category { CategoryId = 4, CategoryName = "Sữa hạt & Đồ uống thực vật", Description = "Sữa yến mạch, sữa hạnh nhân, sữa đậu nành hữu cơ" },
            new Category { CategoryId = 5, CategoryName = "Trà thảo mộc & Cà phê sạch", Description = "Trà hữu cơ, trà hoa khô và cà phê rang mộc" },
            new Category { CategoryId = 6, CategoryName = "Đậu phụ & Đạm thực vật", Description = "Đậu phụ non, tempeh và thực phẩm thuần chay" },
            new Category { CategoryId = 7, CategoryName = "Gia vị & Dầu ép lạnh", Description = "Dầu thực vật ép lạnh, nước tương lên men tự nhiên" },
            new Category { CategoryId = 8, CategoryName = "Đồ ăn vặt lành mạnh", Description = "Bánh gạo lứt, trái cây sấy lạnh, thanh hạt" },
            new Category { CategoryId = 9, CategoryName = "Mì & Phở gạo lứt", Description = "Bún, mì, phở khô làm từ gạo lứt và rau củ" },
            new Category { CategoryId = 10, CategoryName = "Nấm & Rong biển tự nhiên", Description = "Nấm hữu cơ, rong biển khô và gia vị từ tảo" },
            new Category { CategoryId = 11, CategoryName = "Tẩy rửa sinh học", Description = "Nước rửa chén, nước giặt từ bồ hòn và enzyme" },
            new Category { CategoryId = 12, CategoryName = "Chăm sóc cá nhân thiên nhiên", Description = "Xà phòng thảo mộc, dầu gội bồ kết, bàn chải tre" },
            new Category { CategoryId = 13, CategoryName = "Đồ gia dụng bền vững", Description = "Hộp thủy tinh, thớt tre, dụng cụ bếp thân thiện môi trường" },
            new Category { CategoryId = 14, CategoryName = "Đồ dùng tái sử dụng", Description = "Túi vải canvas, bình giữ nhiệt, ống hút inox" },
            new Category { CategoryId = 15, CategoryName = "Bao bì & Vật dụng phân hủy sinh học", Description = "Túi tự hủy sinh học, hộp bã mía, màng bọc sáp ong" });

        // Products - Sản phẩm (15 bản ghi mẫu theo chủ đề Đời Sống Xanh)
        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "8930000000001", ProductName = "Cải bó xôi hữu cơ 300g", Price = 28000m, StockQuantity = 40, CategoryId = 1 },
            new Product { ProductId = 2, Barcode = "8930000000002", ProductName = "Bơ sáp Đắk Lắk hữu cơ 500g", Price = 42000m, StockQuantity = 35, CategoryId = 2 },
            new Product { ProductId = 3, Barcode = "8930000000003", ProductName = "Yến mạch hữu cơ cán dẹt 500g", Price = 65000m, StockQuantity = 45, CategoryId = 3 },
            new Product { ProductId = 4, Barcode = "8930000000004", ProductName = "Sữa yến mạch hữu cơ không đường 1L", Price = 59000m, StockQuantity = 50, CategoryId = 4 },
            new Product { ProductId = 5, Barcode = "8930000000005", ProductName = "Trà xanh hữu cơ Thái Nguyên 100g", Price = 75000m, StockQuantity = 35, CategoryId = 5 },
            new Product { ProductId = 6, Barcode = "8930000000006", ProductName = "Đậu phụ non hữu cơ 300g", Price = 18000m, StockQuantity = 40, CategoryId = 6 },
            new Product { ProductId = 7, Barcode = "8930000000007", ProductName = "Dầu mè đen ép lạnh hữu cơ 250ml", Price = 89000m, StockQuantity = 30, CategoryId = 7 },
            new Product { ProductId = 8, Barcode = "8930000000008", ProductName = "Thanh hạt dinh dưỡng gạo lứt 200g", Price = 54000m, StockQuantity = 60, CategoryId = 8 },
            new Product { ProductId = 9, Barcode = "8930000000009", ProductName = "Phở gạo lứt hữu cơ 300g", Price = 36000m, StockQuantity = 55, CategoryId = 9 },
            new Product { ProductId = 10, Barcode = "8930000000010", ProductName = "Nấm đùi gà hữu cơ 250g", Price = 32000m, StockQuantity = 30, CategoryId = 10 },
            new Product { ProductId = 11, Barcode = "8930000000011", ProductName = "Nước rửa chén bồ hòn 500ml", Price = 48000m, StockQuantity = 40, CategoryId = 11 },
            new Product { ProductId = 12, Barcode = "8930000000012", ProductName = "Xà phòng thảo mộc sả chanh 100g", Price = 45000m, StockQuantity = 45, CategoryId = 12 },
            new Product { ProductId = 13, Barcode = "8930000000013", ProductName = "Hộp thủy tinh bảo quản thực phẩm 600ml", Price = 72000m, StockQuantity = 20, CategoryId = 13 },
            new Product { ProductId = 14, Barcode = "8930000000014", ProductName = "Túi vải canvas đi chợ tái sử dụng", Price = 39000m, StockQuantity = 50, CategoryId = 14 },
            new Product { ProductId = 15, Barcode = "8930000000015", ProductName = "Màng bọc thực phẩm sáp ong (bộ 3 miếng)", Price = 68000m, StockQuantity = 25, CategoryId = 15 });

        // Customers - Khách hàng (15 bản ghi mẫu - địa chỉ TP. HCM sau sắp xếp đơn vị hành chính 2025)
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "24 Nguyễn Trãi, Phường Bến Thành, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "63 Võ Văn Tần, Phường Xuân Hòa, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "128 Quang Trung, Phường Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "52 Nguyễn Gia Trí, Phường Thạnh Mỹ Tây, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "90 Phan Xích Long, Phường Cầu Kiệu, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" },
            new Customer { CustomerId = 6, CustomerName = "Đỗ Mỹ Duyên", PhoneNumber = "0900001006", Address = "46 Hoàng Văn Thụ, Phường Tân Sơn Nhất, TP. HCM", RewardPoints = 210, MembershipRank = "Bạc" },
            new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0900001007", Address = "72 đường 3 Tháng 2, Phường Hòa Hưng, TP. HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0900001008", Address = "35 Nguyễn Thị Thập, Phường Tân Hưng, TP. HCM", RewardPoints = 410, MembershipRank = "Vàng" },
            new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0900001009", Address = "105 Kinh Dương Vương, Phường An Lạc, TP. HCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0900001010", Address = "28 Hoàng Diệu, Phường Xóm Chiếu, TP. HCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 11, CustomerName = "Trương Minh Trọng", PhoneNumber = "0900001011", Address = "41 Nguyễn Ảnh Thủ, Phường Tân Thới Hiệp, TP. HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0900001012", Address = "56 Võ Văn Ngân, Phường Thủ Đức, TP. HCM", RewardPoints = 180, MembershipRank = "Bạc" },
            new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0900001013", Address = "118 Lũy Bán Bích, Phường Tân Phú, TP. HCM", RewardPoints = 290, MembershipRank = "Bạc" },
            new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0900001014", Address = "67 Phạm Thế Hiển, Phường Chánh Hưng, TP. HCM", RewardPoints = 480, MembershipRank = "Vàng" },
            new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0900001015", Address = "84 An Dương Vương, Phường An Đông, TP. HCM", RewardPoints = 35, MembershipRank = "Chuẩn" });

        // Orders - Hóa đơn (15 bản ghi mẫu phân bổ đủ 5 thu ngân cashier01..cashier05 cho Stored Procedure Buổi 5)
        modelBuilder.Entity<Order>().HasData(
            new Order { OrderId = 1, OrderCode = "HD-MAU-001", CreatedDate = new DateTime(2026, 10, 1, 9, 0, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 56000m, RewardPoints = 5 },
            new Order { OrderId = 2, OrderCode = "HD-MAU-002", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 126000m, RewardPoints = 12 },
            new Order { OrderId = 3, OrderCode = "HD-MAU-003", CreatedDate = new DateTime(2026, 10, 1, 11, 0, 0), CustomerId = 3, CashierUsername = "cashier01", TotalItems = 1, FinalAmount = 65000m, RewardPoints = 6 },
            new Order { OrderId = 4, OrderCode = "HD-MAU-004", CreatedDate = new DateTime(2026, 10, 1, 12, 0, 0), CustomerId = 4, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 118000m, RewardPoints = 11 },
            new Order { OrderId = 5, OrderCode = "HD-MAU-005", CreatedDate = new DateTime(2026, 10, 1, 13, 0, 0), CustomerId = 5, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 225000m, RewardPoints = 22 },
            new Order { OrderId = 6, OrderCode = "HD-MAU-006", CreatedDate = new DateTime(2026, 10, 1, 14, 0, 0), CustomerId = 6, CashierUsername = "cashier02", TotalItems = 1, FinalAmount = 18000m, RewardPoints = 1 },
            new Order { OrderId = 7, OrderCode = "HD-MAU-007", CreatedDate = new DateTime(2026, 10, 1, 15, 0, 0), CustomerId = 7, CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 178000m, RewardPoints = 17 },
            new Order { OrderId = 8, OrderCode = "HD-MAU-008", CreatedDate = new DateTime(2026, 10, 1, 16, 0, 0), CustomerId = 8, CashierUsername = "cashier03", TotalItems = 3, FinalAmount = 162000m, RewardPoints = 16 },
            new Order { OrderId = 9, OrderCode = "HD-MAU-009", CreatedDate = new DateTime(2026, 10, 1, 17, 0, 0), CustomerId = 9, CashierUsername = "cashier03", TotalItems = 1, FinalAmount = 36000m, RewardPoints = 3 },
            new Order { OrderId = 10, OrderCode = "HD-MAU-010", CreatedDate = new DateTime(2026, 10, 1, 18, 0, 0), CustomerId = 10, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 64000m, RewardPoints = 6 },
            new Order { OrderId = 11, OrderCode = "HD-MAU-011", CreatedDate = new DateTime(2026, 10, 1, 19, 0, 0), CustomerId = 11, CashierUsername = "cashier04", TotalItems = 3, FinalAmount = 144000m, RewardPoints = 14 },
            new Order { OrderId = 12, OrderCode = "HD-MAU-012", CreatedDate = new DateTime(2026, 10, 1, 20, 0, 0), CustomerId = 12, CashierUsername = "cashier04", TotalItems = 1, FinalAmount = 45000m, RewardPoints = 4 },
            new Order { OrderId = 13, OrderCode = "HD-MAU-013", CreatedDate = new DateTime(2026, 10, 1, 21, 0, 0), CustomerId = 13, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 144000m, RewardPoints = 14 },
            new Order { OrderId = 14, OrderCode = "HD-MAU-014", CreatedDate = new DateTime(2026, 10, 1, 22, 0, 0), CustomerId = 14, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 117000m, RewardPoints = 11 },
            new Order { OrderId = 15, OrderCode = "HD-MAU-015", CreatedDate = new DateTime(2026, 10, 1, 23, 0, 0), CustomerId = 15, CashierUsername = "cashier05", TotalItems = 1, FinalAmount = 68000m, RewardPoints = 6 });

        // OrderDetails - Chi tiết hóa đơn (15 bản ghi mẫu)
        modelBuilder.Entity<OrderDetail>().HasData(
            new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 28000m, LineTotal = 56000m },
            new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 3, UnitPrice = 42000m, LineTotal = 126000m },
            new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 65000m, LineTotal = 65000m },
            new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 2, UnitPrice = 59000m, LineTotal = 118000m },
            new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 3, UnitPrice = 75000m, LineTotal = 225000m },
            new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 1, UnitPrice = 18000m, LineTotal = 18000m },
            new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 2, UnitPrice = 89000m, LineTotal = 178000m },
            new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 3, UnitPrice = 54000m, LineTotal = 162000m },
            new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 1, UnitPrice = 36000m, LineTotal = 36000m },
            new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 2, UnitPrice = 32000m, LineTotal = 64000m },
            new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 3, UnitPrice = 48000m, LineTotal = 144000m },
            new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
            new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 2, UnitPrice = 72000m, LineTotal = 144000m },
            new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 3, UnitPrice = 39000m, LineTotal = 117000m },
            new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 1, UnitPrice = 68000m, LineTotal = 68000m });
    }
}
