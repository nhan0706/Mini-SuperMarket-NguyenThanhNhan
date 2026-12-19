using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Cashier,Warehouse")]
public class CategoriesController(SupermarketDbContext database) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await database.Categories.AsNoTracking()
            .OrderBy(item => item.CategoryId).ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await database.Categories.AsNoTracking()
            .SingleOrDefaultAsync(item => item.CategoryId == id, cancellationToken);
        return item is null ? NotFound(new { message = "Không tìm thấy nhóm hàng!" }) : Ok(item);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
        }

        keyword = keyword.Trim();
        var items = await database.Categories.AsNoTracking()
            .Where(item => item.CategoryName.Contains(keyword))
            .OrderBy(item => item.CategoryId).ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Create(Category category, CancellationToken cancellationToken)
    {
        category.CategoryId = 0;
        category.CategoryName = category.CategoryName.Trim();
        database.Categories.Add(category);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            return Conflict(new { message = "Tên nhóm hàng đã tồn tại!" });
        }

        return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, Category changes, CancellationToken cancellationToken)
    {
        var category = await database.Categories.FindAsync([id], cancellationToken);
        if (category is null)
        {
            return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
        }

        category.CategoryName = changes.CategoryName.Trim();
        category.Description = changes.Description;
        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            return Conflict(new { message = "Tên nhóm hàng đã tồn tại!" });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var category = await database.Categories.FindAsync([id], cancellationToken);
        if (category is null)
        {
            return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
        }

        database.Categories.Remove(category);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1451 })
        {
            return Conflict(new { message = "Nhóm hàng đang có sản phẩm nên không thể xóa!" });
        }

        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard()
    {
        return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });
    }

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos()
    {
        return Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
    }
}
