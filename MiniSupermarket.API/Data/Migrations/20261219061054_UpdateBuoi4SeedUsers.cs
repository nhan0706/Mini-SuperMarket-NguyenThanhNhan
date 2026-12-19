using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBuoi4SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                SET FOREIGN_KEY_CHECKS = 0;
                UPDATE Orders SET CashierUsername = 'cashier01' WHERE CashierUsername IN ('cashier', 'nhanvien03', 'nhanvien05', 'nhanvien07', 'nhanvien09', 'nhanvien11', 'nhanvien13', 'nhanvien15');
                UPDATE Orders SET CashierUsername = 'admin01' WHERE CashierUsername = 'admin';
                """);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                column: "CashierUsername",
                value: "cashier01");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "AQAAAAIAAYagAAAAEHSowr57+nDZ+6pgJSaKotdmoRs9ERuWgi1OK4PCCBKjLsfrAprUUnbWuHvETtrM2Q==", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", true, "AQAAAAIAAYagAAAAELrIvOa88URiPE9BfHbCIbSexNMlM2/NZHPOHZjp054negOZs6EMi6pXIRRKY7uu8A==", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "AQAAAAIAAYagAAAAEIa9nvFoHAo30U/Hze5C8sQlnwr5V6Qe5X5/I18QKfKfqMP+2WYIZWc/q+2N0qpLwg==", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", true, "AQAAAAIAAYagAAAAEByd5gMBO3WhatWPDfp/AzBZ1ROKcbRhZrUw1HruAcXYHOdJZlPXu4vdr3r9x2o4Ng==", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "AQAAAAIAAYagAAAAEN3p6rDlt9qMK5vSJrAqmU0ut8edpDPHDYJZqTaBsayv329fgFCsNwZVhxptOYiMkw==", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "AQAAAAIAAYagAAAAEIPHMaSwY8Z599HRevBNfYmUelb04RhNOS91TLx+M7QDvaTEAak8WHE2xpgr4uB9+w==", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "AQAAAAIAAYagAAAAEPk8HJ0YnzP1rCJh+UBQlzvPlFPp3+u+JGsxCG2M7ZbhaaRI5OFWy2FtW1oW5rhokA==", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", true, "AQAAAAIAAYagAAAAEAhEIApwC6JhxSJqrOd2DIb70eaaTL5mbSitG8v6X8exI7IxGrjP2OwLhjv5ysI9OQ==", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "AQAAAAIAAYagAAAAEPmBuKjGlJlIHnmX8N7XCRJcdrNZivZMBthcjPUoGsrGDBPACw7CcyJ37cCYtMGccw==", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "AQAAAAIAAYagAAAAEOWJnHBuGEodPEh+FCcs1wv+u1E8df1SxivLdcjuhHSKOnVIlwNRKIM1dQ0O6yhxqA==", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "AQAAAAIAAYagAAAAEFGXyp5leR/4EbgeeC7z13/EmNC96Qrzi50mR96C1rGMQPmJ+fC4CbZEeLJFVcPcAQ==", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "AQAAAAIAAYagAAAAEGQFZzJy9TQgJH1bULWD3tRisv+/SBqW0DTv62W4vaL5fl5B8n2tEJ/bA0AAReqBCg==", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "AQAAAAIAAYagAAAAEAajZl01HCn4c3co7uK5Ty3S9GEANpyyMqiIb0XTCzSYGa6MVT3NSFv85Mhvd3abqw==", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", true, "AQAAAAIAAYagAAAAEK6NofzpCzEhTT1Ec3n8LY8vbr+xedCWEvMQsRkZrxqMunPCl6mCtfXlMnzCa7h3YA==", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "AQAAAAIAAYagAAAAEOhvyqZmyU8Yr2HQdpGi/KHWHQ1eKNvfZdM9prDvSVcdzv7+7Wu4ho/Bo7QZmSfMtg==", "Admin", "supervisor" }
                });

            migrationBuilder.Sql("SET FOREIGN_KEY_CHECKS = 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                SET FOREIGN_KEY_CHECKS = 0;
                UPDATE Orders SET CashierUsername = 'cashier' WHERE CashierUsername IN ('cashier01', 'cashier02', 'cashier03', 'cashier04', 'cashier05', 'cashier06');
                UPDATE Orders SET CashierUsername = 'admin' WHERE CashierUsername IN ('admin01', 'admin02', 'admin_backup', 'supervisor');
                """);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                column: "CashierUsername",
                value: "cashier");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Minh Tâm", true, "AQAAAAIAAYagAAAAEHSowr57+nDZ+6pgJSaKotdmoRs9ERuWgi1OK4PCCBKjLsfrAprUUnbWuHvETtrM2Q==", "Admin", "admin" },
                    { 2, "Trần Ngọc Hân", true, "AQAAAAIAAYagAAAAELrIvOa88URiPE9BfHbCIbSexNMlM2/NZHPOHZjp054negOZs6EMi6pXIRRKY7uu8A==", "Cashier", "cashier" },
                    { 3, "Đặng Minh Khang", true, "AQAAAAIAAYagAAAAEIa9nvFoHAo30U/Hze5C8sQlnwr5V6Qe5X5/I18QKfKfqMP+2WYIZWc/q+2N0qpLwg==", "Cashier", "nhanvien03" },
                    { 4, "Vũ Thị Thanh Trúc", true, "AQAAAAIAAYagAAAAEByd5gMBO3WhatWPDfp/AzBZ1ROKcbRhZrUw1HruAcXYHOdJZlPXu4vdr3r9x2o4Ng==", "Warehouse", "nhanvien04" },
                    { 5, "Phan Quang Huy", true, "AQAAAAIAAYagAAAAEN3p6rDlt9qMK5vSJrAqmU0ut8edpDPHDYJZqTaBsayv329fgFCsNwZVhxptOYiMkw==", "Cashier", "nhanvien05" },
                    { 6, "Nguyễn Thị Hồng Vy", true, "AQAAAAIAAYagAAAAEIPHMaSwY8Z599HRevBNfYmUelb04RhNOS91TLx+M7QDvaTEAak8WHE2xpgr4uB9+w==", "Warehouse", "nhanvien06" },
                    { 7, "Trần Đức Hòa", true, "AQAAAAIAAYagAAAAEPk8HJ0YnzP1rCJh+UBQlzvPlFPp3+u+JGsxCG2M7ZbhaaRI5OFWy2FtW1oW5rhokA==", "Cashier", "nhanvien07" },
                    { 8, "Lê Bảo Ngọc", true, "AQAAAAIAAYagAAAAEAhEIApwC6JhxSJqrOd2DIb70eaaTL5mbSitG8v6X8exI7IxGrjP2OwLhjv5ysI9OQ==", "Warehouse", "nhanvien08" },
                    { 9, "Phạm Anh Tuấn", true, "AQAAAAIAAYagAAAAEPmBuKjGlJlIHnmX8N7XCRJcdrNZivZMBthcjPUoGsrGDBPACw7CcyJ37cCYtMGccw==", "Cashier", "nhanvien09" },
                    { 10, "Huỳnh Mai Phương", true, "AQAAAAIAAYagAAAAEOWJnHBuGEodPEh+FCcs1wv+u1E8df1SxivLdcjuhHSKOnVIlwNRKIM1dQ0O6yhxqA==", "Warehouse", "nhanvien10" },
                    { 11, "Võ Thành Đạt", true, "AQAAAAIAAYagAAAAEFGXyp5leR/4EbgeeC7z13/EmNC96Qrzi50mR96C1rGMQPmJ+fC4CbZEeLJFVcPcAQ==", "Cashier", "nhanvien11" },
                    { 12, "Đỗ Thùy Linh", true, "AQAAAAIAAYagAAAAEGQFZzJy9TQgJH1bULWD3tRisv+/SBqW0DTv62W4vaL5fl5B8n2tEJ/bA0AAReqBCg==", "Warehouse", "nhanvien12" },
                    { 13, "Bùi Gia Bảo", true, "AQAAAAIAAYagAAAAEAajZl01HCn4c3co7uK5Ty3S9GEANpyyMqiIb0XTCzSYGa6MVT3NSFv85Mhvd3abqw==", "Cashier", "nhanvien13" },
                    { 14, "Ngô Khánh An", true, "AQAAAAIAAYagAAAAEK6NofzpCzEhTT1Ec3n8LY8vbr+xedCWEvMQsRkZrxqMunPCl6mCtfXlMnzCa7h3YA==", "Warehouse", "nhanvien14" },
                    { 15, "Dương Minh Châu", true, "AQAAAAIAAYagAAAAEOhvyqZmyU8Yr2HQdpGi/KHWHQ1eKNvfZdM9prDvSVcdzv7+7Wu4ho/Bo7QZmSfMtg==", "Cashier", "nhanvien15" }
                });

            migrationBuilder.Sql("SET FOREIGN_KEY_CHECKS = 1;");
        }
    }
}
