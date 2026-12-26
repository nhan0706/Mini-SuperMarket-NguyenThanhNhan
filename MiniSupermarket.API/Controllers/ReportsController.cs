/*
 * Họ tên sinh viên: Nguyễn Thành Nhân
 * Mã sinh viên: 2124110299
 * Lớp học phần: CCQ2411G
 * Mô tả: Tiết 3 - Controller ADO.NET thực thi Stored Procedures xuất báo cáo doanh thu
 *        (sp_GetRevenueByCashier, sp_GetRevenueByDateRange, sp_GetTop5SellingProducts).
 */
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class ReportsController(IConfiguration configuration) : ControllerBase
{
    private string GetConnectionString() =>
        configuration.GetConnectionString("Supermarket")
        ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:Supermarket.");

    // =========================================================================
    // GET: api/reports/revenue-by-cashier
    // Thực thi Stored Procedure sp_GetRevenueByCashier qua MySqlDataReader
    // =========================================================================
    [HttpGet("revenue-by-cashier")]
    public IActionResult GetRevenueByCashier()
    {
        var reportList = new List<CashierRevenueDto>();

        using var connection = new MySqlConnection(GetConnectionString());
        using var command = new MySqlCommand("sp_GetRevenueByCashier", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                reportList.Add(ReadCashierRevenueRow(reader));
            }
        }
        catch (MySqlException ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Lỗi thực thi Stored Procedure sp_GetRevenueByCashier: " + ex.Message
            });
        }

        return Ok(new
        {
            success = true,
            generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            totalCashiers = reportList.Count,
            grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
            data = reportList
        });
    }

    // =========================================================================
    // BÀI TẬP 3.1: DOANH THU THEO KHOẢNG NGÀY (CÓ THAM SỐ @FromDate, @ToDate)
    // GET: api/reports/revenue-by-date-range?fromDate=2026-10-01&toDate=2026-10-01
    // =========================================================================
    [HttpGet("revenue-by-date-range")]
    public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var start = (fromDate ?? new DateTime(2026, 10, 1)).Date;
        var rawEnd = toDate ?? DateTime.Today;
        var end = rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddSeconds(-1) : rawEnd;

        if (end < start)
        {
            return BadRequest(new { success = false, message = "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!" });
        }

        var reportList = new List<CashierRevenueDto>();
        using var connection = new MySqlConnection(GetConnectionString());
        using var command = new MySqlCommand("sp_GetRevenueByDateRange", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@FromDate", MySqlDbType.DateTime).Value = start;
        command.Parameters.Add("@ToDate", MySqlDbType.DateTime).Value = end;

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                reportList.Add(ReadCashierRevenueRow(reader));
            }
        }
        catch (MySqlException ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Lỗi thực thi Stored Procedure sp_GetRevenueByDateRange: " + ex.Message
            });
        }

        return Ok(new
        {
            success = true,
            fromDate = start.ToString("yyyy-MM-dd HH:mm:ss"),
            toDate = end.ToString("yyyy-MM-dd HH:mm:ss"),
            generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            totalCashiers = reportList.Count,
            grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
            data = reportList
        });
    }

    // =========================================================================
    // BÀI TẬP 3.2: TOP 5 SẢN PHẨM BÁN CHẠY NHẤT (sp_GetTop5SellingProducts)
    // GET: api/reports/top5-selling-products
    // =========================================================================
    [HttpGet("top5-selling-products")]
    public IActionResult GetTop5SellingProducts()
    {
        var topProducts = new List<TopSellingProductDto>();

        using var connection = new MySqlConnection(GetConnectionString());
        using var command = new MySqlCommand("sp_GetTop5SellingProducts", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                topProducts.Add(new TopSellingProductDto
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString()!,
                    ProductName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!,
                    TotalQuantitySold = reader["TotalQuantitySold"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalQuantitySold"]),
                    TotalRevenue = reader["TotalRevenue"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalRevenue"])
                });
            }
        }
        catch (MySqlException ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Lỗi thực thi Stored Procedure sp_GetTop5SellingProducts: " + ex.Message
            });
        }

        return Ok(new
        {
            success = true,
            generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            data = topProducts
        });
    }

    private static CashierRevenueDto ReadCashierRevenueRow(MySqlDataReader reader) => new()
    {
        CashierUsername = reader["CashierUsername"] == DBNull.Value ? string.Empty : reader["CashierUsername"].ToString()!,
        TotalOrders = reader["TotalOrders"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalOrders"]),
        TotalRevenue = reader["TotalRevenue"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalRevenue"]),
        TotalPointsAwarded = reader["TotalPointsAwarded"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalPointsAwarded"])
    };
}
