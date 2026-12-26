/*
 * Họ tên sinh viên: Nguyễn Thành Nhân
 * Mã sinh viên: 2124110299
 * Lớp học phần: CCQ2411G
 * Mô tả: Tiết 2 - Controller ADO.NET thuần (MySqlConnector):
 *        Tra cứu mã vạch siêu tốc (MySqlDataReader), tải đệm ngoại tuyến (DataTable + MySqlDataAdapter),
 *        lọc tồn kho thấp (Bài tập 2.1) và đếm sản phẩm theo danh mục (Bài tập 2.2).
 */
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers;

public sealed class ProductLookupDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

public sealed class CategoryProductCountDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int Total { get; set; }
}

[Route("api/ado-products")]
[ApiController]
[Authorize(Roles = "Admin,Cashier,Warehouse")]
public class AdoProductController(IConfiguration configuration) : ControllerBase
{
    private string GetConnectionString() =>
        configuration.GetConnectionString("Supermarket")
        ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:Supermarket.");

    // =========================================================================
    // THAO TÁC 1: TRA CỨU THEO MÃ VẠCH (CONNECTED MODE - MYSQLDATAREADER)
    // GET: api/ado-products/barcode/8930000000001
    // =========================================================================
    [HttpGet("barcode/{barcode}")]
    public IActionResult GetProductByBarcode(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
        {
            return BadRequest(new { message = "Mã vạch không được để trống!" });
        }

        using var connection = new MySqlConnection(GetConnectionString());
        const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                               FROM Products
                               WHERE Barcode = @Barcode";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.Add("@Barcode", MySqlDbType.VarChar, 50).Value = barcode.Trim();

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var productDto = new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString()!,
                    ProductName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!,
                    Price = Convert.ToDecimal(reader["Price"]),
                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                };

                return Ok(productDto);
            }
        }
        catch (MySqlException ex)
        {
            return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
        }

        return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode.Trim()}" });
    }

    // =========================================================================
    // THAO TÁC 2: TẢI DANH SÁCH LƯU ĐỆM (DISCONNECTED MODE - DATATABLE & ADAPTER)
    // GET: api/ado-products/disconnected-cache
    // =========================================================================
    [HttpGet("disconnected-cache")]
    public IActionResult GetProductsDisconnected()
    {
        var productTable = new DataTable("CachedProducts");

        try
        {
            using var connection = new MySqlConnection(GetConnectionString());
            const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                   FROM Products
                                   ORDER BY ProductId ASC";

            using var command = new MySqlCommand(query, connection);
            using var adapter = new MySqlDataAdapter(command);
            // Fill() tự mở connection -> đọc dữ liệu vào DataTable -> tự đóng connection
            adapter.Fill(productTable);
        }
        catch (MySqlException ex)
        {
            return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
        }

        // Duyệt dữ liệu hoàn toàn trên RAM (không cần kết nối CSDL nữa)
        var resultList = new List<ProductLookupDto>(productTable.Rows.Count);
        foreach (DataRow row in productTable.Rows)
        {
            resultList.Add(new ProductLookupDto
            {
                ProductId = Convert.ToInt32(row["ProductId"]),
                Barcode = row["Barcode"] == DBNull.Value ? string.Empty : row["Barcode"].ToString()!,
                ProductName = row["ProductName"] == DBNull.Value ? string.Empty : row["ProductName"].ToString()!,
                Price = Convert.ToDecimal(row["Price"]),
                StockQuantity = Convert.ToInt32(row["StockQuantity"])
            });
        }

        return Ok(new
        {
            totalLoaded = productTable.Rows.Count,
            cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            data = resultList
        });
    }

    // =========================================================================
    // BÀI TẬP 2.1: LỌC SẢN PHẨM CÓ TỒN KHO THẤP (CONNECTED MODE - MYSQLDATAREADER)
    // GET: api/ado-products/filter-stock?minStock=50
    // =========================================================================
    [HttpGet("filter-stock")]
    [Authorize(Roles = "Admin,Warehouse")]
    public IActionResult FilterLowStock([FromQuery] int minStock = 50)
    {
        if (minStock < 0)
        {
            return BadRequest(new { message = "Ngưỡng tồn kho tối thiểu phải >= 0!" });
        }

        var items = new List<ProductLookupDto>();
        using var connection = new MySqlConnection(GetConnectionString());
        const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                               FROM Products
                               WHERE StockQuantity <= @MinStock
                               ORDER BY StockQuantity ASC, ProductId ASC";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.Add("@MinStock", MySqlDbType.Int32).Value = minStock;

        try
        {
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString()!,
                    ProductName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!,
                    Price = Convert.ToDecimal(reader["Price"]),
                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                });
            }
        }
        catch (MySqlException ex)
        {
            return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
        }

        return Ok(new
        {
            minStock,
            totalFound = items.Count,
            data = items
        });
    }

    // =========================================================================
    // BÀI TẬP 2.2: ĐẾM SỐ SẢN PHẨM THEO TỪNG DANH MỤC (DISCONNECTED - DATATABLE)
    // GET: api/ado-products/count-by-category
    // =========================================================================
    [HttpGet("count-by-category")]
    public IActionResult CountByCategory()
    {
        var table = new DataTable("CategoryProductCounts");

        try
        {
            using var connection = new MySqlConnection(GetConnectionString());
            const string query = @"SELECT c.CategoryId, c.CategoryName, COUNT(p.ProductId) AS Total
                                   FROM Categories c
                                   LEFT JOIN Products p ON c.CategoryId = p.CategoryId
                                   GROUP BY c.CategoryId, c.CategoryName
                                   ORDER BY c.CategoryId ASC";

            using var command = new MySqlCommand(query, connection);
            using var adapter = new MySqlDataAdapter(command);
            adapter.Fill(table);
        }
        catch (MySqlException ex)
        {
            return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
        }

        var result = new List<CategoryProductCountDto>(table.Rows.Count);
        foreach (DataRow row in table.Rows)
        {
            result.Add(new CategoryProductCountDto
            {
                CategoryId = Convert.ToInt32(row["CategoryId"]),
                CategoryName = row["CategoryName"] == DBNull.Value ? string.Empty : row["CategoryName"].ToString()!,
                Total = Convert.ToInt32(row["Total"])
            });
        }

        return Ok(new
        {
            totalCategories = result.Count,
            data = result
        });
    }
}
