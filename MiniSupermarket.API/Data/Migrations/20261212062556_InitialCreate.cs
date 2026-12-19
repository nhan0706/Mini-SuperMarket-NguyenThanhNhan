using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CategoryName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CustomerName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn", collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FullName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.UniqueConstraint("AK_Users_Username", x => x.Username);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Barcode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProductName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SellingPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.CheckConstraint("CK_Products_CostPrice", "CostPrice >= 0");
                    table.CheckConstraint("CK_Products_SellingPrice", "SellingPrice >= 0");
                    table.CheckConstraint("CK_Products_StockQuantity", "StockQuantity >= 0");
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    CashierUsername = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_CashierUsername",
                        column: x => x.CashierUsername,
                        principalTable: "Users",
                        principalColumn: "Username",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.CheckConstraint("CK_OrderDetails_Quantity", "Quantity > 0");
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_unicode_ci");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bánh kẹo & Đồ ăn vặt", "Snack, bánh quy, kẹo dẻo" },
                    { 2, "Nước giải khát & Trà", "Nước ngọt, nước khoáng, trà" },
                    { 3, "Sữa & Sản phẩm từ sữa", "Sữa tươi, sữa chua, phô mai" },
                    { 4, "Mì gói & Thực phẩm ăn liền", "Mì ăn liền, phở khô, cháo gói" },
                    { 5, "Gia vị & Dầu ăn", "Nước mắm, hạt nêm, dầu thực vật" },
                    { 6, "Đồ hộp", "Thịt, cá và rau củ đóng hộp" },
                    { 7, "Vệ sinh nhà cửa", "Nước rửa chén và đồ lau dọn" },
                    { 8, "Gạo & Ngũ cốc", "Gạo, yến mạch và các loại hạt" },
                    { 9, "Rau củ", "Rau củ theo mùa" },
                    { 10, "Trái cây", "Trái cây tươi" },
                    { 11, "Thực phẩm đông lạnh", "Hàng bảo quản đông lạnh" },
                    { 12, "Chăm sóc cá nhân", "Xà phòng, dầu gội và kem đánh răng" },
                    { 13, "Đồ gia dụng", "Vật dụng gia đình" },
                    { 14, "Đồ dùng tái sử dụng", "Túi vải và bình nước" },
                    { 15, "Trứng & Đậu phụ", "Thực phẩm tươi đóng gói" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Quận Gò Vấp, TP. HCM", "Lê Văn C", "Chuẩn", "0983344556", 10 },
                    { 4, "Quận Bình Thạnh, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "Quận Phú Nhuận, TP. HCM", "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, null, "Đỗ Mỹ Duyên", "Bạc", "0900001006", 210 },
                    { 7, null, "Hoàng Quốc Bảo", "Chuẩn", "0900001007", 15 },
                    { 8, null, "Bùi Lan Hương", "Vàng", "0900001008", 410 },
                    { 9, null, "Đặng Tuấn Kiệt", "Chuẩn", "0900001009", 95 },
                    { 10, null, "Ngô Thanh Vân", "Bạch Kim", "0900001010", 650 },
                    { 11, null, "Trương Minh Trọng", "Chuẩn", "0900001011", 30 },
                    { 12, null, "Lý Mỹ Lệ", "Bạc", "0900001012", 180 },
                    { 13, null, "Vũ Đức Thịnh", "Bạc", "0900001013", 290 },
                    { 14, null, "Phan Bích Thủy", "Vàng", "0900001014", 480 },
                    { 15, null, "Dương Gia Huy", "Chuẩn", "0900001015", 35 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Quản trị viên", true, "AQAAAAIAAYagAAAAEHSowr57+nDZ+6pgJSaKotdmoRs9ERuWgi1OK4PCCBKjLsfrAprUUnbWuHvETtrM2Q==", "Admin", "admin" },
                    { 2, "Thu ngân", true, "AQAAAAIAAYagAAAAELrIvOa88URiPE9BfHbCIbSexNMlM2/NZHPOHZjp054negOZs6EMi6pXIRRKY7uu8A==", "Cashier", "cashier" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 3, "Nhân viên mẫu 03", false, "/w==", "Cashier", "nhanvien03" },
                    { 4, "Nhân viên mẫu 04", false, "/w==", "Warehouse", "nhanvien04" },
                    { 5, "Nhân viên mẫu 05", false, "/w==", "Cashier", "nhanvien05" },
                    { 6, "Nhân viên mẫu 06", false, "/w==", "Warehouse", "nhanvien06" },
                    { 7, "Nhân viên mẫu 07", false, "/w==", "Cashier", "nhanvien07" },
                    { 8, "Nhân viên mẫu 08", false, "/w==", "Warehouse", "nhanvien08" },
                    { 9, "Nhân viên mẫu 09", false, "/w==", "Cashier", "nhanvien09" },
                    { 10, "Nhân viên mẫu 10", false, "/w==", "Warehouse", "nhanvien10" },
                    { 11, "Nhân viên mẫu 11", false, "/w==", "Cashier", "nhanvien11" },
                    { 12, "Nhân viên mẫu 12", false, "/w==", "Warehouse", "nhanvien12" },
                    { 13, "Nhân viên mẫu 13", false, "/w==", "Cashier", "nhanvien13" },
                    { 14, "Nhân viên mẫu 14", false, "/w==", "Warehouse", "nhanvien14" },
                    { 15, "Nhân viên mẫu 15", false, "/w==", "Cashier", "nhanvien15" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier", new DateTime(2026, 10, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, 48000m, "HD-MAU-001", 4, 2 },
                    { 2, "cashier", new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, 36000m, "HD-MAU-002", 3, 3 },
                    { 3, "cashier", new DateTime(2026, 10, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), 3, 34000m, "HD-MAU-003", 3, 1 },
                    { 4, "cashier", new DateTime(2026, 10, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), 4, 19000m, "HD-MAU-004", 1, 2 },
                    { 5, "cashier", new DateTime(2026, 10, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), 5, 147000m, "HD-MAU-005", 14, 3 },
                    { 6, "cashier", new DateTime(2026, 10, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), 6, 19000m, "HD-MAU-006", 1, 1 },
                    { 7, "cashier", new DateTime(2026, 10, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), 7, 58000m, "HD-MAU-007", 5, 2 },
                    { 8, "cashier", new DateTime(2026, 10, 1, 16, 0, 0, 0, DateTimeKind.Unspecified), 8, 174000m, "HD-MAU-008", 17, 3 },
                    { 9, "cashier", new DateTime(2026, 10, 1, 17, 0, 0, 0, DateTimeKind.Unspecified), 9, 12000m, "HD-MAU-009", 1, 1 },
                    { 10, "cashier", new DateTime(2026, 10, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), 10, 70000m, "HD-MAU-010", 7, 2 },
                    { 11, "cashier", new DateTime(2026, 10, 1, 19, 0, 0, 0, DateTimeKind.Unspecified), 11, 135000m, "HD-MAU-011", 13, 3 },
                    { 12, "cashier", new DateTime(2026, 10, 1, 20, 0, 0, 0, DateTimeKind.Unspecified), 12, 21000m, "HD-MAU-012", 2, 1 },
                    { 13, "cashier", new DateTime(2026, 10, 1, 21, 0, 0, 0, DateTimeKind.Unspecified), 13, 96000m, "HD-MAU-013", 9, 2 },
                    { 14, "cashier", new DateTime(2026, 10, 1, 22, 0, 0, 0, DateTimeKind.Unspecified), 14, 96000m, "HD-MAU-014", 9, 3 },
                    { 15, "cashier", new DateTime(2026, 10, 1, 23, 0, 0, 0, DateTimeKind.Unspecified), 15, 33000m, "HD-MAU-015", 3, 1 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "8930000000001", 1, 18000m, "Bánh quy yến mạch", 24000m, 60, "Gói" },
                    { 2, "8930000000002", 2, 8000m, "Trà xanh nguyên chất 450ml", 12000m, 100, "Chai" },
                    { 3, "8930000000003", 3, 26000m, "Sữa tươi không đường 1L", 34000m, 45, "Hộp" },
                    { 4, "8930000000004", 4, 6500m, "Phở bò ăn liền", 9500m, 80, "Gói" },
                    { 5, "8930000000005", 5, 39000m, "Dầu đậu nành 1L", 49000m, 35, "Chai" },
                    { 6, "8930000000006", 6, 14500m, "Cá nục sốt cà", 19000m, 40, "Hộp" },
                    { 7, "8930000000007", 7, 22000m, "Nước rửa chén hương chanh", 29000m, 30, "Chai" },
                    { 8, "8930000000008", 8, 46000m, "Gạo thơm 2kg", 58000m, 25, "Túi" },
                    { 9, "8930000000009", 9, 8500m, "Cải thìa 300g", 12000m, 20, "Bó" },
                    { 10, "8930000000010", 10, 26000m, "Táo đỏ 500g", 35000m, 20, "Túi" },
                    { 11, "8930000000011", 11, 34000m, "Há cảo rau củ đông lạnh", 45000m, 25, "Gói" },
                    { 12, "8930000000012", 12, 15000m, "Xà phòng dịu nhẹ", 21000m, 40, "Bánh" },
                    { 13, "8930000000013", 13, 35000m, "Hộp thủy tinh 500ml", 48000m, 15, "Hộp" },
                    { 14, "8930000000014", 14, 20000m, "Túi vải đi chợ", 32000m, 30, "Cái" },
                    { 15, "8930000000015", 15, 25000m, "Trứng gà hộp 10 quả", 33000m, 35, "Hộp" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 48000m, 1, 1, 2, 24000m },
                    { 2, 36000m, 2, 2, 3, 12000m },
                    { 3, 34000m, 3, 3, 1, 34000m },
                    { 4, 19000m, 4, 4, 2, 9500m },
                    { 5, 147000m, 5, 5, 3, 49000m },
                    { 6, 19000m, 6, 6, 1, 19000m },
                    { 7, 58000m, 7, 7, 2, 29000m },
                    { 8, 174000m, 8, 8, 3, 58000m },
                    { 9, 12000m, 9, 9, 1, 12000m },
                    { 10, 70000m, 10, 10, 2, 35000m },
                    { 11, 135000m, 11, 11, 3, 45000m },
                    { 12, 21000m, 12, 12, 1, 21000m },
                    { 13, 96000m, 13, 13, 2, 48000m },
                    { 14, 96000m, 14, 14, 3, 32000m },
                    { 15, 33000m, 15, 15, 1, 33000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CashierUsername",
                table: "Orders",
                column: "CashierUsername");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
