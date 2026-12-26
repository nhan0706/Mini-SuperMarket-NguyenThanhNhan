using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBuoi5StoredProceduresAndOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                column: "CashierUsername",
                value: "cashier02");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "CashierUsername",
                value: "cashier02");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                column: "CashierUsername",
                value: "cashier02");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                column: "CashierUsername",
                value: "cashier03");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                column: "CashierUsername",
                value: "cashier03");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "CashierUsername",
                value: "cashier04");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                column: "CashierUsername",
                value: "cashier04");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                column: "CashierUsername",
                value: "cashier04");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                column: "CashierUsername",
                value: "cashier05");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                column: "CashierUsername",
                value: "cashier05");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                column: "CashierUsername",
                value: "cashier05");

            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetRevenueByCashier;");
            migrationBuilder.Sql("""
                CREATE PROCEDURE sp_GetRevenueByCashier()
                BEGIN
                    SELECT
                        CashierUsername,
                        COUNT(OrderId) AS TotalOrders,
                        COALESCE(SUM(FinalAmount), 0) AS TotalRevenue,
                        COALESCE(SUM(RewardPoints), 0) AS TotalPointsAwarded
                    FROM Orders
                    GROUP BY CashierUsername
                    ORDER BY TotalRevenue DESC;
                END
                """);

            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetRevenueByDateRange;");
            migrationBuilder.Sql("""
                CREATE PROCEDURE sp_GetRevenueByDateRange(
                    IN FromDate DATETIME,
                    IN ToDate DATETIME
                )
                BEGIN
                    SELECT
                        CashierUsername,
                        COUNT(OrderId) AS TotalOrders,
                        COALESCE(SUM(FinalAmount), 0) AS TotalRevenue,
                        COALESCE(SUM(RewardPoints), 0) AS TotalPointsAwarded
                    FROM Orders
                    WHERE CreatedDate >= FromDate AND CreatedDate <= ToDate
                    GROUP BY CashierUsername
                    ORDER BY TotalRevenue DESC;
                END
                """);

            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetTop5SellingProducts;");
            migrationBuilder.Sql("""
                CREATE PROCEDURE sp_GetTop5SellingProducts()
                BEGIN
                    SELECT
                        p.ProductId,
                        p.Barcode,
                        p.ProductName,
                        COALESCE(SUM(od.Quantity), 0) AS TotalQuantitySold,
                        COALESCE(SUM(od.LineTotal), 0) AS TotalRevenue
                    FROM OrderDetails od
                    INNER JOIN Products p ON od.ProductId = p.ProductId
                    GROUP BY p.ProductId, p.Barcode, p.ProductName
                    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC
                    LIMIT 5;
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetRevenueByCashier;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetRevenueByDateRange;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetTop5SellingProducts;");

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
        }
    }
}
