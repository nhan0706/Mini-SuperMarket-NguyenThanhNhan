using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/order-details")]
[Authorize(Roles = "Admin,Cashier")]
public class OrderDetailsController(SupermarketDbContext database) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<OrderDetail>>> GetAll(int? orderId, CancellationToken token)
    {
        var source = database.OrderDetails.AsNoTracking();
        if (orderId.HasValue)
        {
            var visible = await VisibleOrders().AnyAsync(order => order.OrderId == orderId, token);
            if (!visible) return NotFound();
            source = source.Where(detail => detail.OrderId == orderId);
        }

        return Ok(await VisibleDetails(source).OrderByDescending(detail => detail.OrderDetailId).ToListAsync(token));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDetail>> GetById(int id, CancellationToken token)
    {
        var line = await VisibleDetails(database.OrderDetails.AsNoTracking().Where(detail => detail.OrderDetailId == id))
            .SingleOrDefaultAsync(token);
        return line is null ? NotFound() : Ok(line);
    }

    private IQueryable<Order> VisibleOrders() => database.VisibleOrders(User.Identity?.Name, User.IsInRole("Admin"));

    private IQueryable<OrderDetail> VisibleDetails(IQueryable<OrderDetail> source)
    {
        return from detail in source
               join order in VisibleOrders() on detail.OrderId equals order.OrderId
               select detail;
    }
}
