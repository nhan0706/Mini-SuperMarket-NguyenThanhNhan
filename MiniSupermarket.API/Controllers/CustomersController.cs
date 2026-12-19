using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController(SupermarketDbContext database) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await database.Customers.AsNoTracking()
            .OrderBy(item => item.CustomerId).ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await database.Customers.AsNoTracking()
            .SingleOrDefaultAsync(item => item.CustomerId == id, cancellationToken);
        return item is null ? NotFound(new { message = "Không tìm thấy khách hàng!" }) : Ok(item);
    }

    [HttpGet("phone/{phoneNumber}")]
    public async Task<IActionResult> GetByPhone(string phoneNumber, CancellationToken cancellationToken)
    {
        var phone = phoneNumber.Trim();
        var item = await database.Customers.AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.PhoneNumber == phone, cancellationToken);
        return item is null ? NotFound(new { message = "Không tìm thấy khách hàng với số điện thoại này!" }) : Ok(item);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
        }

        keyword = keyword.Trim();
        var items = await database.Customers.AsNoTracking()
            .Where(item => item.CustomerName.Contains(keyword) || item.PhoneNumber.Contains(keyword))
            .OrderBy(item => item.CustomerId).ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Create(Customer customer, CancellationToken cancellationToken)
    {
        customer.CustomerId = 0;
        customer.CustomerName = customer.CustomerName.Trim();
        if (!User.IsInRole("Admin"))
        {
            // Thu ngân chỉ đăng ký khách hàng mới với 0 điểm và hạng Chuẩn
            customer.RewardPoints = 0;
            customer.MembershipRank = "Chuẩn";
        }
        database.Customers.Add(customer);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
        }

        return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Update(int id, Customer changes, CancellationToken cancellationToken)
    {
        var customer = await database.Customers.FindAsync([id], cancellationToken);
        if (customer is null)
        {
            return NotFound(new { message = "Không tìm thấy khách hàng!" });
        }

        customer.CustomerName = changes.CustomerName.Trim();
        customer.PhoneNumber = changes.PhoneNumber;
        customer.Address = changes.Address;
        if (User.IsInRole("Admin"))
        {
            // Chỉ Admin được điều chỉnh tay điểm tích lũy và hạng thành viên
            customer.RewardPoints = changes.RewardPoints;
            customer.MembershipRank = changes.MembershipRank;
        }
        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound(new { message = "Không tìm thấy khách hàng!" });
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var customer = await database.Customers.FindAsync([id], cancellationToken);
        if (customer is null)
        {
            return NotFound(new { message = "Không tìm thấy khách hàng!" });
        }

        database.Customers.Remove(customer);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound(new { message = "Không tìm thấy khách hàng!" });
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1451 })
        {
            return Conflict(new { message = "Khách hàng đã có hóa đơn nên không thể xóa!" });
        }

        return NoContent();
    }
}
