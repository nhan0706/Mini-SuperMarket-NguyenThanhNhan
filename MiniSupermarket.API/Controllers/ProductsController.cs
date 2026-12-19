using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier,Warehouse")]
public class ProductsController(SupermarketDbContext database) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll(string? keyword, int? categoryId, CancellationToken token)
    {
        var query = database.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(item => item.ProductName.Contains(keyword) || item.Barcode.Contains(keyword));
        }
        if (categoryId.HasValue)
        {
            query = query.Where(item => item.CategoryId == categoryId);
        }
        return Ok(await query.OrderBy(item => item.ProductId).ToListAsync(token));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id, CancellationToken token)
    {
        var item = await database.Products.AsNoTracking().SingleOrDefaultAsync(product => product.ProductId == id, token);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<ActionResult<Product>> GetByBarcode(string barcode, CancellationToken token)
    {
        var code = barcode.Trim();
        var item = await database.Products.AsNoTracking()
            .SingleOrDefaultAsync(product => product.Barcode == code, token);
        return item is null ? NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" }) : Ok(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<ActionResult<Product>> Create(Product input, CancellationToken token)
    {
        var item = new Product
        {
            Barcode = input.Barcode.Trim(),
            ProductName = input.ProductName.Trim(),
            CategoryId = input.CategoryId,
            Price = input.Price,
            StockQuantity = input.StockQuantity
        };
        database.Products.Add(item);
        var error = await SaveProductAsync(token);
        if (error is not null) return error;

        return CreatedAtAction(nameof(GetById), new { id = item.ProductId }, item);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, ProductChanges input, CancellationToken token)
    {
        var item = await database.Products.FindAsync([id], token);
        if (item is null) return NotFound();

        if (!User.IsInRole("Admin") && input.Price != item.Price)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { message = "Chỉ quản trị viên (Admin) mới có quyền thay đổi giá bán sản phẩm!" });
        }

        item.Barcode = input.Barcode.Trim();
        item.ProductName = input.ProductName.Trim();
        item.CategoryId = input.CategoryId;
        if (User.IsInRole("Admin"))
        {
            item.Price = input.Price;
        }

        return await SaveProductAsync(token) ?? NoContent();
    }

    [HttpPost("{id:int}/stock")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> AdjustStock(int id, StockChange input, CancellationToken token)
    {
        if (input.Delta == 0) return BadRequest(new { message = "Số lượng điều chỉnh phải khác 0." });

        var updated = await database.Products.Where(item => item.ProductId == id &&
                (long)item.StockQuantity + input.Delta >= 0 &&
                (long)item.StockQuantity + input.Delta <= int.MaxValue)
            .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.StockQuantity,
                item => item.StockQuantity + input.Delta), token);
        if (updated == 1) return NoContent();

        return await database.Products.AnyAsync(item => item.ProductId == id, token)
            ? Conflict(new { message = "Số lượng tồn kho sau điều chỉnh nằm ngoài giới hạn." })
            : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken token)
    {
        try
        {
            var deleted = await database.Products.Where(item => item.ProductId == id).ExecuteDeleteAsync(token);
            return deleted == 0 ? NotFound() : NoContent();
        }
        catch (MySqlException error) when (error.Number == 1451)
        {
            return Conflict(new { message = "Sản phẩm đã xuất hiện trong hóa đơn." });
        }
    }

    private async Task<ActionResult?> SaveProductAsync(CancellationToken token)
    {
        try
        {
            await database.SaveChangesAsync(token);
            return null;
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            return Conflict(new { message = "Mã vạch đã tồn tại." });
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1452 })
        {
            return BadRequest(new { message = "Nhóm hàng không tồn tại." });
        }
    }
}
