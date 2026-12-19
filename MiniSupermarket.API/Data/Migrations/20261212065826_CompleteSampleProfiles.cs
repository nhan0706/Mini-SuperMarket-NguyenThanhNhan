using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class CompleteSampleProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "24 Nguyễn Trãi, Quận 1, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "63 Võ Văn Tần, Quận 3, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "128 Quang Trung, Quận Gò Vấp, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                column: "Address",
                value: "52 Nguyễn Gia Trí, Quận Bình Thạnh, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                column: "Address",
                value: "90 Phan Xích Long, Quận Phú Nhuận, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "46 Hoàng Văn Thụ, Quận Tân Bình, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "Address",
                value: "72 đường 3 Tháng 2, Quận 10, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                column: "Address",
                value: "35 Nguyễn Thị Thập, Quận 7, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                column: "Address",
                value: "105 Kinh Dương Vương, Quận Bình Tân, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                column: "Address",
                value: "28 Hoàng Diệu, Quận 4, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                column: "Address",
                value: "41 Nguyễn Ảnh Thủ, Quận 12, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12,
                column: "Address",
                value: "56 Võ Văn Ngân, TP. Thủ Đức, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13,
                column: "Address",
                value: "118 Lũy Bán Bích, Quận Tân Phú, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14,
                column: "Address",
                value: "67 Phạm Thế Hiển, Quận 8, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                column: "Address",
                value: "84 An Dương Vương, Quận 5, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "FullName",
                value: "Nguyễn Minh Tâm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "FullName",
                value: "Trần Ngọc Hân");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Đặng Minh Khang", "AQAAAAIAAYagAAAAEIa9nvFoHAo30U/Hze5C8sQlnwr5V6Qe5X5/I18QKfKfqMP+2WYIZWc/q+2N0qpLwg==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Vũ Thị Thanh Trúc", "AQAAAAIAAYagAAAAEByd5gMBO3WhatWPDfp/AzBZ1ROKcbRhZrUw1HruAcXYHOdJZlPXu4vdr3r9x2o4Ng==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Phan Quang Huy", "AQAAAAIAAYagAAAAEN3p6rDlt9qMK5vSJrAqmU0ut8edpDPHDYJZqTaBsayv329fgFCsNwZVhxptOYiMkw==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nguyễn Thị Hồng Vy", "AQAAAAIAAYagAAAAEIPHMaSwY8Z599HRevBNfYmUelb04RhNOS91TLx+M7QDvaTEAak8WHE2xpgr4uB9+w==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Trần Đức Hòa", "AQAAAAIAAYagAAAAEPk8HJ0YnzP1rCJh+UBQlzvPlFPp3+u+JGsxCG2M7ZbhaaRI5OFWy2FtW1oW5rhokA==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Lê Bảo Ngọc", "AQAAAAIAAYagAAAAEAhEIApwC6JhxSJqrOd2DIb70eaaTL5mbSitG8v6X8exI7IxGrjP2OwLhjv5ysI9OQ==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Phạm Anh Tuấn", "AQAAAAIAAYagAAAAEPmBuKjGlJlIHnmX8N7XCRJcdrNZivZMBthcjPUoGsrGDBPACw7CcyJ37cCYtMGccw==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Huỳnh Mai Phương", "AQAAAAIAAYagAAAAEOWJnHBuGEodPEh+FCcs1wv+u1E8df1SxivLdcjuhHSKOnVIlwNRKIM1dQ0O6yhxqA==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Võ Thành Đạt", "AQAAAAIAAYagAAAAEFGXyp5leR/4EbgeeC7z13/EmNC96Qrzi50mR96C1rGMQPmJ+fC4CbZEeLJFVcPcAQ==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Đỗ Thùy Linh", "AQAAAAIAAYagAAAAEGQFZzJy9TQgJH1bULWD3tRisv+/SBqW0DTv62W4vaL5fl5B8n2tEJ/bA0AAReqBCg==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Bùi Gia Bảo", "AQAAAAIAAYagAAAAEAajZl01HCn4c3co7uK5Ty3S9GEANpyyMqiIb0XTCzSYGa6MVT3NSFv85Mhvd3abqw==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Ngô Khánh An", "AQAAAAIAAYagAAAAEK6NofzpCzEhTT1Ec3n8LY8vbr+xedCWEvMQsRkZrxqMunPCl6mCtfXlMnzCa7h3YA==", true });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Dương Minh Châu", "AQAAAAIAAYagAAAAEOhvyqZmyU8Yr2HQdpGi/KHWHQ1eKNvfZdM9prDvSVcdzv7+7Wu4ho/Bo7QZmSfMtg==", true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "Quận 1, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "Quận 3, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "Quận Gò Vấp, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                column: "Address",
                value: "Quận Bình Thạnh, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                column: "Address",
                value: "Quận Phú Nhuận, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "FullName",
                value: "Quản trị viên");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "FullName",
                value: "Thu ngân");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 03", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 04", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 05", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 06", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 07", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 08", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 09", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 10", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 11", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 12", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 13", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 14", "/w==", false });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "PasswordHash", "IsActive" },
                values: new object[] { "Nhân viên mẫu 15", "/w==", false });
        }
    }
}
