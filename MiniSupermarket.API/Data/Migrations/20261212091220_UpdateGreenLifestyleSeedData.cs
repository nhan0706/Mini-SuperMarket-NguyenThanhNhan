using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGreenLifestyleSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau củ hữu cơ", "Rau lá, củ quả canh tác hữu cơ đạt chuẩn" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây sạch theo mùa", "Trái cây tươi canh tác an toàn, không dư lượng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Ngũ cốc & Hạt dinh dưỡng", "Gạo lứt, yến mạch và các loại hạt hữu cơ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa hạt & Đồ uống thực vật", "Sữa yến mạch, sữa hạnh nhân, sữa đậu nành hữu cơ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trà thảo mộc & Cà phê sạch", "Trà hữu cơ, trà hoa khô và cà phê rang mộc" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đậu phụ & Đạm thực vật", "Đậu phụ non, tempeh và thực phẩm thuần chay" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gia vị & Dầu ép lạnh", "Dầu thực vật ép lạnh, nước tương lên men tự nhiên" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ ăn vặt lành mạnh", "Bánh gạo lứt, trái cây sấy lạnh, thanh hạt" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mì & Phở gạo lứt", "Bún, mì, phở khô làm từ gạo lứt và rau củ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nấm & Rong biển tự nhiên", "Nấm hữu cơ, rong biển khô và gia vị từ tảo" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Tẩy rửa sinh học", "Nước rửa chén, nước giặt từ bồ hòn và enzyme" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Chăm sóc cá nhân thiên nhiên", "Xà phòng thảo mộc, dầu gội bồ kết, bàn chải tre" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ gia dụng bền vững", "Hộp thủy tinh, thớt tre, dụng cụ bếp thân thiện môi trường" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14,
                column: "Description",
                value: "Túi vải canvas, bình giữ nhiệt, ống hút inox");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Bao bì & Vật dụng phân hủy sinh học", "Túi tự hủy sinh học, hộp bã mía, màng bọc sáp ong" });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 56000m, 28000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 126000m, 42000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 65000m, 65000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 118000m, 59000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 225000m, 75000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 18000m, 18000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 178000m, 89000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 162000m, 54000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 36000m, 36000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 64000m, 32000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 144000m, 48000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 45000m, 45000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 144000m, 72000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 117000m, 39000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 68000m, 68000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 56000m, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 126000m, 12 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 65000m, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 118000m, 11 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 225000m, 22 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "FinalAmount",
                value: 18000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 178000m, 17 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 162000m, 16 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 36000m, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 64000m, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 144000m, 14 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 45000m, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 144000m, 14 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 117000m, 11 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 68000m, 6 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 28000m, "Cải bó xôi hữu cơ 300g", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 42000m, "Bơ sáp Đắk Lắk hữu cơ 500g", 35 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 65000m, "Yến mạch hữu cơ cán dẹt 500g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 59000m, "Sữa yến mạch hữu cơ không đường 1L", 50 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 75000m, "Trà xanh hữu cơ Thái Nguyên 100g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 18000m, "Đậu phụ non hữu cơ 300g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 89000m, "Dầu mè đen ép lạnh hữu cơ 250ml" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 54000m, "Thanh hạt dinh dưỡng gạo lứt 200g", 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 36000m, "Phở gạo lứt hữu cơ 300g", 55 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 32000m, "Nấm đùi gà hữu cơ 250g", 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 48000m, "Nước rửa chén bồ hòn 500ml", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 45000m, "Xà phòng thảo mộc sả chanh 100g", 45 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 72000m, "Hộp thủy tinh bảo quản thực phẩm 600ml", 20 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 39000m, "Túi vải canvas đi chợ tái sử dụng", 50 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 68000m, "Màng bọc thực phẩm sáp ong (bộ 3 miếng)", 25 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Bánh kẹo & Đồ ăn vặt", "Snack, bánh quy, kẹo dẻo" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nước giải khát & Trà", "Nước ngọt, nước khoáng, trà" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa & Sản phẩm từ sữa", "Sữa tươi, sữa chua, phô mai" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mì gói & Thực phẩm ăn liền", "Mì ăn liền, phở khô, cháo gói" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gia vị & Dầu ăn", "Nước mắm, hạt nêm, dầu thực vật" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ hộp", "Thịt, cá và rau củ đóng hộp" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Vệ sinh nhà cửa", "Nước rửa chén và đồ lau dọn" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gạo & Ngũ cốc", "Gạo, yến mạch và các loại hạt" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau củ", "Rau củ theo mùa" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây", "Trái cây tươi" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Thực phẩm đông lạnh", "Hàng bảo quản đông lạnh" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Chăm sóc cá nhân", "Xà phòng, dầu gội và kem đánh răng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ gia dụng", "Vật dụng gia đình" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14,
                column: "Description",
                value: "Túi vải và bình nước");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trứng & Đậu phụ", "Thực phẩm tươi đóng gói" });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 48000m, 24000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 36000m, 12000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 34000m, 34000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 19000m, 9500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 147000m, 49000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 19000m, 19000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 58000m, 29000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 174000m, 58000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 12000m, 12000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 70000m, 35000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 135000m, 45000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 21000m, 21000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 96000m, 48000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 96000m, 32000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 33000m, 33000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 48000m, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 36000m, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 34000m, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 19000m, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 147000m, 14 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "FinalAmount",
                value: 19000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 58000m, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 174000m, 17 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 12000m, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 70000m, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 135000m, 13 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 21000m, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 96000m, 9 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 96000m, 9 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "FinalAmount", "RewardPoints" },
                values: new object[] { 33000m, 3 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 24000m, "Bánh quy yến mạch", 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 12000m, "Trà xanh nguyên chất 450ml", 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 34000m, "Sữa tươi không đường 1L" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 9500m, "Phở bò ăn liền", 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 49000m, "Dầu đậu nành 1L" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 19000m, "Cá nục sốt cà" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 29000m, "Nước rửa chén hương chanh" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 58000m, "Gạo thơm 2kg", 25 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 12000m, "Cải thìa 300g", 20 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 35000m, "Táo đỏ 500g", 20 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 45000m, "Há cảo rau củ đông lạnh", 25 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 21000m, "Xà phòng dịu nhẹ", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 48000m, "Hộp thủy tinh 500ml", 15 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 32000m, "Túi vải đi chợ", 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 33000m, "Trứng gà hộp 10 quả", 35 });
        }
    }
}
