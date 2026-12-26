/*
 * Họ tên sinh viên: Nguyễn Thành Nhân
 * Mã sinh viên: 2124110299
 * Lớp học phần: CCQ2411G
 * Mô tả: Tiết 5 & Bài tập mở rộng - API Thanh toán POS đa bảng (POST /api/checkout)
 *        và Hủy hóa đơn hoàn kho (DELETE /api/checkout/cancel/{orderId}) bảo vệ bởi MySqlTransaction (ACID).
 */
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Cashier")]
public class CheckoutController(IConfiguration configuration) : ControllerBase
{
    private string GetConnectionString() =>
        configuration.GetConnectionString("Supermarket")
        ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:Supermarket.");

    // =========================================================================
    // POST: api/checkout
    // Chức năng: Thanh toán hóa đơn, lưu chi tiết, trừ tồn kho và cộng điểm thưởng trong 1 Transaction ACID
    // =========================================================================
    [HttpPost]
    public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto request)
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            return BadRequest(new { success = false, message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
        }

        if (request.CustomerId <= 0)
        {
            return BadRequest(new { success = false, message = "Vui lòng chọn khách hàng hợp lệ!" });
        }

        if (request.Items.Any(item => item is null || item.ProductId <= 0 || item.Quantity <= 0 || item.Quantity > 10000))
        {
            return BadRequest(new { success = false, message = "Sản phẩm hoặc số lượng mua không hợp lệ (1–10.000)!" });
        }

        var authenticatedUser = User.Identity?.Name;
        var cashierUsername = User.IsInRole("Admin") && !string.IsNullOrWhiteSpace(request.CashierUsername)
            ? request.CashierUsername.Trim()
            : authenticatedUser ?? request.CashierUsername.Trim();

        if (string.IsNullOrWhiteSpace(cashierUsername))
        {
            return BadRequest(new { success = false, message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
        }

        using var connection = new MySqlConnection(GetConnectionString());
        connection.Open();

        // KHỞI TẠO TRANSACTION BẢO VỆ CHUẨN ACID
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            // Kiểm tra khách hàng tồn tại
            using (var cmdCheckCustomer = new MySqlCommand(
                "SELECT COUNT(*) FROM Customers WHERE CustomerId = @CustomerId", connection, transaction))
            {
                cmdCheckCustomer.Parameters.Add("@CustomerId", MySqlDbType.Int32).Value = request.CustomerId;
                int customerCount = Convert.ToInt32(cmdCheckCustomer.ExecuteScalar());
                if (customerCount == 0)
                {
                    throw new InvalidOperationException($"Không tìm thấy khách hàng có ID: {request.CustomerId}!");
                }
            }

            int totalItems = request.Items.Sum(i => i.Quantity);
            string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            // =================================================================
            // BƯỚC 1: TẠO HÓA ĐƠN TỔNG THỂ TRONG BẢNG Orders (LẤY OrderId TỰ TĂNG)
            // =================================================================
            const string insertOrderSql = @"
                INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                VALUES (@OrderCode, NOW(), @CashierUsername, @CustomerId, @TotalItems, 0, 0);
                SELECT LAST_INSERT_ID();";

            int orderId;
            using (var cmdOrder = new MySqlCommand(insertOrderSql, connection, transaction))
            {
                cmdOrder.Parameters.Add("@OrderCode", MySqlDbType.VarChar, 50).Value = orderCode;
                cmdOrder.Parameters.Add("@CashierUsername", MySqlDbType.VarChar, 50).Value = cashierUsername;
                cmdOrder.Parameters.Add("@CustomerId", MySqlDbType.Int32).Value = request.CustomerId;
                cmdOrder.Parameters.Add("@TotalItems", MySqlDbType.Int32).Value = totalItems;

                orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
            }

            // =================================================================
            // BƯỚC 2 & 3: XỬ LÝ TỪNG MÓN HÀNG (KIỂM TRA TỒN KHO, LƯU CHI TIẾT, TRỪ KHO)
            // =================================================================
            decimal finalAmount = 0m;
            foreach (var item in request.Items)
            {
                int currentStock;
                string productName;
                decimal serverPrice;

                const string checkStockSql = @"SELECT StockQuantity, ProductName, Price
                                               FROM Products
                                               WHERE ProductId = @ProductId
                                               FOR UPDATE";
                using (var cmdCheck = new MySqlCommand(checkStockSql, connection, transaction))
                {
                    cmdCheck.Parameters.Add("@ProductId", MySqlDbType.Int32).Value = item.ProductId;
                    using var reader = cmdCheck.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}!");
                    }
                    currentStock = Convert.ToInt32(reader["StockQuantity"]);
                    productName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!;
                    serverPrice = Convert.ToDecimal(reader["Price"]);
                }

                // Kiểm soát tồn kho: nếu không đủ -> ném ngoại lệ để Rollback toàn bộ giao dịch
                if (currentStock < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                        $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                }

                // Luôn lấy giá bán chuẩn từ CSDL để chống chỉnh sửa giá phía client
                decimal lineTotal = serverPrice * item.Quantity;
                finalAmount += lineTotal;

                const string insertDetailSql = @"
                    INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                    VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";
                using (var cmdDetail = new MySqlCommand(insertDetailSql, connection, transaction))
                {
                    cmdDetail.Parameters.Add("@OrderId", MySqlDbType.Int32).Value = orderId;
                    cmdDetail.Parameters.Add("@ProductId", MySqlDbType.Int32).Value = item.ProductId;
                    cmdDetail.Parameters.Add("@Quantity", MySqlDbType.Int32).Value = item.Quantity;
                    cmdDetail.Parameters.Add("@UnitPrice", MySqlDbType.Decimal).Value = serverPrice;
                    cmdDetail.Parameters.Add("@LineTotal", MySqlDbType.Decimal).Value = lineTotal;
                    cmdDetail.ExecuteNonQuery();
                }

                const string updateStockSql = @"
                    UPDATE Products
                    SET StockQuantity = StockQuantity - @Qty
                    WHERE ProductId = @ProductId";
                using (var cmdStock = new MySqlCommand(updateStockSql, connection, transaction))
                {
                    cmdStock.Parameters.Add("@Qty", MySqlDbType.Int32).Value = item.Quantity;
                    cmdStock.Parameters.Add("@ProductId", MySqlDbType.Int32).Value = item.ProductId;
                    cmdStock.ExecuteNonQuery();
                }
            }

            // Quy tắc tích điểm siêu thị: mỗi 10.000đ mua hàng được 1 điểm thưởng
            int rewardPoints = (int)(finalAmount / 10000m);

            // Cập nhật tổng tiền và điểm thưởng chính xác vào hóa đơn vừa tạo
            const string finalizeOrderSql = @"
                UPDATE Orders
                SET FinalAmount = @FinalAmount, RewardPoints = @RewardPoints
                WHERE OrderId = @OrderId";
            using (var cmdFinalize = new MySqlCommand(finalizeOrderSql, connection, transaction))
            {
                cmdFinalize.Parameters.Add("@FinalAmount", MySqlDbType.Decimal).Value = finalAmount;
                cmdFinalize.Parameters.Add("@RewardPoints", MySqlDbType.Int32).Value = rewardPoints;
                cmdFinalize.Parameters.Add("@OrderId", MySqlDbType.Int32).Value = orderId;
                cmdFinalize.ExecuteNonQuery();
            }

            // =================================================================
            // BƯỚC 4: CỘNG ĐIỂM TÍCH LŨY CHO KHÁCH HÀNG TRONG BẢNG Customers
            // =================================================================
            if (rewardPoints > 0)
            {
                const string updatePointsSql = @"
                    UPDATE Customers
                    SET RewardPoints = RewardPoints + @Points
                    WHERE CustomerId = @CustomerId";
                using var cmdCustomer = new MySqlCommand(updatePointsSql, connection, transaction);
                cmdCustomer.Parameters.Add("@Points", MySqlDbType.Int32).Value = rewardPoints;
                cmdCustomer.Parameters.Add("@CustomerId", MySqlDbType.Int32).Value = request.CustomerId;
                cmdCustomer.ExecuteNonQuery();
            }

            // =================================================================
            // BƯỚC 5: XÁC NHẬN LƯU VĨNH VIỄN TOÀN BỘ THAO TÁC (COMMIT)
            // =================================================================
            transaction.Commit();

            return Ok(new
            {
                success = true,
                message = "Thanh toán hóa đơn POS thành công!",
                orderId,
                orderCode,
                totalItems,
                finalAmount,
                rewardPointsAdded = rewardPoints
            });
        }
        catch (Exception ex)
        {
            // =================================================================
            // BƯỚC 6: HOÀN TÁC TOÀN BỘ DỮ LIỆU KHI CÓ BẤT KỲ LỖI NÀO (ROLLBACK)
            // =================================================================
            try
            {
                transaction.Rollback();
            }
            catch (Exception rollbackEx)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                });
            }

            return BadRequest(new
            {
                success = false,
                message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                errorDetail = ex.Message
            });
        }
    }

    // =========================================================================
    // BÀI TẬP MỞ RỘNG (TIẾT 5): HỦY HÓA ĐƠN & HOÀN TRẢ TỒN KHO BẰNG TRANSACTION
    // DELETE: api/checkout/cancel/{orderId} (Chỉ Admin)
    // =========================================================================
    [HttpDelete("cancel/{orderId:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult CancelOrder(int orderId)
    {
        using var connection = new MySqlConnection(GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            // 1. Kiểm tra hóa đơn và lấy CustomerId, RewardPoints
            int customerId;
            int pointsToDeduct;
            const string getOrderSql = "SELECT CustomerId, RewardPoints FROM Orders WHERE OrderId = @OrderId FOR UPDATE";
            using (var cmdGet = new MySqlCommand(getOrderSql, connection, transaction))
            {
                cmdGet.Parameters.Add("@OrderId", MySqlDbType.Int32).Value = orderId;
                using var reader = cmdGet.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                }
                customerId = Convert.ToInt32(reader["CustomerId"]);
                pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
            }

            // 2. Lấy danh sách sản phẩm cần hoàn trả tồn kho
            var itemsToRestore = new List<(int ProductId, int Quantity)>();
            const string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";
            using (var cmdDetails = new MySqlCommand(getDetailsSql, connection, transaction))
            {
                cmdDetails.Parameters.Add("@OrderId", MySqlDbType.Int32).Value = orderId;
                using var reader = cmdDetails.ExecuteReader();
                while (reader.Read())
                {
                    itemsToRestore.Add((
                        Convert.ToInt32(reader["ProductId"]),
                        Convert.ToInt32(reader["Quantity"])));
                }
            }

            // 3. Hoàn trả số lượng tồn kho vào bảng Products
            const string restoreStockSql = @"
                UPDATE Products
                SET StockQuantity = StockQuantity + @Qty
                WHERE ProductId = @ProductId";
            foreach (var item in itemsToRestore)
            {
                using var cmdRestore = new MySqlCommand(restoreStockSql, connection, transaction);
                cmdRestore.Parameters.Add("@Qty", MySqlDbType.Int32).Value = item.Quantity;
                cmdRestore.Parameters.Add("@ProductId", MySqlDbType.Int32).Value = item.ProductId;
                cmdRestore.ExecuteNonQuery();
            }

            // 4. Khấu trừ điểm thưởng đã tích của khách hàng (không để âm)
            if (pointsToDeduct > 0)
            {
                const string deductPointsSql = @"
                    UPDATE Customers
                    SET RewardPoints = CASE
                        WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                        ELSE 0
                    END
                    WHERE CustomerId = @CustomerId";
                using var cmdDeduct = new MySqlCommand(deductPointsSql, connection, transaction);
                cmdDeduct.Parameters.Add("@Pts", MySqlDbType.Int32).Value = pointsToDeduct;
                cmdDeduct.Parameters.Add("@CustomerId", MySqlDbType.Int32).Value = customerId;
                cmdDeduct.ExecuteNonQuery();
            }

            // 5. Xóa chi tiết hóa đơn trước để đảm bảo toàn vẹn khóa ngoại
            using (var cmdDelDetails = new MySqlCommand("DELETE FROM OrderDetails WHERE OrderId = @OrderId", connection, transaction))
            {
                cmdDelDetails.Parameters.Add("@OrderId", MySqlDbType.Int32).Value = orderId;
                cmdDelDetails.ExecuteNonQuery();
            }

            // 6. Xóa hóa đơn tổng trong bảng Orders
            using (var cmdDelOrder = new MySqlCommand("DELETE FROM Orders WHERE OrderId = @OrderId", connection, transaction))
            {
                cmdDelOrder.Parameters.Add("@OrderId", MySqlDbType.Int32).Value = orderId;
                cmdDelOrder.ExecuteNonQuery();
            }

            // 7. Commit toàn bộ chuỗi thao tác
            transaction.Commit();

            return Ok(new
            {
                success = true,
                message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
            });
        }
        catch (Exception ex)
        {
            try
            {
                transaction.Rollback();
            }
            catch (Exception rollbackEx)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi nghiêm trọng khi Rollback hủy đơn: " + rollbackEx.Message
                });
            }

            return BadRequest(new
            {
                success = false,
                message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                errorDetail = ex.Message
            });
        }
    }
}
