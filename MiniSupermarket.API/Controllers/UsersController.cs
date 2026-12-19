using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController(SupermarketDbContext database, IPasswordHasher<User> passwords) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UserView>>> GetAll(string? keyword, CancellationToken token)
    {
        var query = database.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(item => item.Username.Contains(keyword) || item.FullName.Contains(keyword));
        }
        return Ok(await query.OrderBy(item => item.UserId)
            .Select(item => new UserView(item.UserId, item.Username, item.FullName, item.Role, item.IsActive))
            .ToListAsync(token));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserView>> GetById(int id, CancellationToken token)
    {
        var user = await database.Users.AsNoTracking().SingleOrDefaultAsync(item => item.UserId == id, token);
        return user is null ? NotFound() : Ok(ToView(user));
    }

    [HttpPost]
    public async Task<ActionResult<UserView>> Create(CreateUserRequest input, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(input.Password)) return BadRequest(new { message = "Vui lòng nhập mật khẩu." });
        var user = new User
        {
            Username = input.Username.ToLowerInvariant(),
            FullName = input.FullName.Trim(),
            Role = input.Role,
            IsActive = input.IsActive
        };
        user.PasswordHash = passwords.HashPassword(user, input.Password);
        database.Users.Add(user);
        try
        {
            await database.SaveChangesAsync(token);
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            return Conflict(new { message = "Tên đăng nhập đã tồn tại." });
        }
        return CreatedAtAction(nameof(GetById), new { id = user.UserId }, ToView(user));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserRequest input, CancellationToken token)
    {
        var user = await database.Users.FindAsync([id], token);
        if (user is null) return NotFound();
        if (IsProtected(user) && (!input.IsActive || input.Role != "Admin"))
        {
            return Conflict(new { message = "Không thể khóa hoặc đổi vai trò của quản trị viên gốc hoặc tài khoản đang đăng nhập." });
        }
        if (input.Password is not null && string.IsNullOrWhiteSpace(input.Password))
        {
            return BadRequest(new { message = "Mật khẩu mới không được toàn dấu cách." });
        }

        user.FullName = input.FullName.Trim();
        user.Role = input.Role;
        user.IsActive = input.IsActive;
        if (input.Password is not null)
        {
            user.PasswordHash = passwords.HashPassword(user, input.Password);
        }

        try
        {
            await database.SaveChangesAsync(token);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken token)
    {
        var user = await database.Users.FindAsync([id], token);
        if (user is null) return NotFound();
        if (IsProtected(user)) return Conflict(new { message = "Không thể xóa tài khoản quản trị viên gốc hoặc tài khoản đang đăng nhập." });

        try
        {
            database.Users.Remove(user);
            await database.SaveChangesAsync(token);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1451 })
        {
            return Conflict(new { message = "Tài khoản đã lập hóa đơn. Có thể khóa tài khoản." });
        }
        return NoContent();
    }

    private bool IsProtected(User user) => user.UserId == 1 || user.Username == User.Identity?.Name;

    private static UserView ToView(User user) => new(user.UserId, user.Username, user.FullName, user.Role, user.IsActive);
}
