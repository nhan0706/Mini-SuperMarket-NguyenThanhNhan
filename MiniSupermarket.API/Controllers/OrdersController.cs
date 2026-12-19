using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public class OrdersController(SupermarketDbContext database) : ControllerBase
{
    private const int MaxRewardPoints = 1000000;
    private const decimal MaxAmount = 9999999999999999.99m;

    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAll(string? keyword, CancellationToken token)
    {
        var orders = VisibleOrders();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            orders = orders.Where(order => order.OrderCode.Contains(keyword) || order.CashierUsername.Contains(keyword) ||
                database.Customers.Any(customer => customer.CustomerId == order.CustomerId &&
                    customer.CustomerName.Contains(keyword)));
        }
        return Ok(await orders.OrderByDescending(order => order.OrderId).ToListAsync(token));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetById(int id, CancellationToken token)
    {
        var order = await VisibleOrders().SingleOrDefaultAsync(item => item.OrderId == id, token);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpGet("quick-report")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<QuickReportResponse>> GetQuickReport(DateTime? date, CancellationToken token)
    {
        var targetDate = (date ?? DateTime.Today).Date;
        var nextDate = targetDate.AddDays(1);

        var dayOrders = database.Orders.AsNoTracking()
            .Where(order => order.CreatedDate >= targetDate && order.CreatedDate < nextDate);

        var orders = await dayOrders
            .OrderByDescending(order => order.OrderId)
            .ToListAsync(token);

        var totalOrders = orders.Count;
        var totalRevenue = orders.Sum(order => order.FinalAmount);

        var bestSeller = await (
            from detail in database.OrderDetails.AsNoTracking()
            join order in dayOrders on detail.OrderId equals order.OrderId
            join product in database.Products.AsNoTracking() on detail.ProductId equals product.ProductId
            group detail by new { product.ProductId, product.ProductName } into grouped
            orderby grouped.Sum(item => item.Quantity) descending
            select new
            {
                grouped.Key.ProductName,
                Quantity = grouped.Sum(item => item.Quantity)
            })
            .FirstOrDefaultAsync(token);

        return Ok(new QuickReportResponse(
            targetDate,
            totalOrders,
            totalRevenue,
            bestSeller?.ProductName ?? "Chưa có dữ liệu",
            bestSeller?.Quantity ?? 0,
            orders));
    }

    [HttpPost]
    public async Task<ActionResult<Order>> Checkout(CheckoutRequest request, CancellationToken token)
    {
        if (request.RequestId == Guid.Empty || request.Lines.Any(line => line is null))
        {
            return BadRequest(new { message = "Dữ liệu giao dịch không hợp lệ." });
        }

        var items = request.Lines.GroupBy(line => line.ProductId)
            .OrderBy(group => group.Key)
            .Select(group => new CheckoutLine { ProductId = group.Key, Quantity = group.Sum(line => line.Quantity) })
            .ToArray();
        if (items.Any(line => line.Quantity > 10000))
        {
            return BadRequest(new { message = "Mỗi sản phẩm được bán tối đa 10.000 đơn vị trong một hóa đơn." });
        }

        var cashier = User.Identity!.Name!;
        var orderCode = $"HD-{request.RequestId ?? Guid.NewGuid():N}";
        var existing = await FindByCode(orderCode, token);
        if (existing is not null)
        {
            return await MatchPreviousOrder(existing, cashier, request.CustomerId, items, token);
        }

        try
        {
            await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, token);
            var order = new Order
            {
                OrderCode = orderCode,
                CreatedDate = DateTime.Now,
                CashierUsername = cashier,
                CustomerId = request.CustomerId,
                TotalItems = items.Sum(item => item.Quantity)
            };
            if (!await database.Customers.AnyAsync(item => item.CustomerId == request.CustomerId, token))
            {
                return BadRequest(new { message = "Khách hàng không tồn tại." });
            }

            // Ghi khóa giao dịch trước khi điều chỉnh tồn kho, để hai lần gửi cùng mã không tạo hai hóa đơn.
            database.Orders.Add(order);
            await database.SaveChangesAsync(token);

            foreach (var item in items)
            {
                var changed = await database.Products.Where(product => product.ProductId == item.ProductId &&
                        product.StockQuantity >= item.Quantity)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(product => product.StockQuantity,
                        product => product.StockQuantity - item.Quantity), token);
                if (changed == 0)
                {
                    return Conflict(new { message = $"Sản phẩm #{item.ProductId} không tồn tại hoặc không đủ tồn kho." });
                }

                var price = await database.Products.Where(product => product.ProductId == item.ProductId)
                    .Select(product => product.Price).SingleAsync(token);
                var total = price * item.Quantity;
                order.FinalAmount += total;
                if (order.FinalAmount > MaxAmount || order.FinalAmount / 10000m >= MaxRewardPoints + 1)
                {
                    return BadRequest(new { message = "Tổng hóa đơn vượt giới hạn cho phép." });
                }

                database.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = price,
                    LineTotal = total
                });
            }

            order.RewardPoints = (int)(order.FinalAmount / 10000m);
            if (order.RewardPoints > 0)
            {
                var credited = await database.Customers.Where(customer => customer.CustomerId == order.CustomerId &&
                        customer.RewardPoints <= MaxRewardPoints - order.RewardPoints)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(customer => customer.RewardPoints,
                        customer => customer.RewardPoints + order.RewardPoints), token);
                if (credited == 0)
                {
                    return Conflict(new { message = "Điểm tích lũy của khách hàng sẽ vượt giới hạn." });
                }
            }

            await database.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            var previous = await FindByCode(orderCode, token);
            if (previous is not null)
            {
                return await MatchPreviousOrder(previous, cashier, request.CustomerId, items, token);
            }
            return Conflict(new { message = "Mã giao dịch đã được dùng." });
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1452 })
        {
            return Conflict(new { message = "Thông tin khách hàng hoặc nhân viên đã thay đổi. Vui lòng tải lại." });
        }
        catch (Exception error) when (IsWriteConflict(error))
        {
            return Conflict(new { message = "Dữ liệu đang được cập nhật. Vui lòng thử lại." });
        }

        var created = (await FindByCode(orderCode, token))!;
        return CreatedAtAction(nameof(GetById), new { id = created.OrderId }, created);
    }

    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Cancel(int id, CancellationToken token)
    {
        try
        {
            await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, token);
            var order = await database.Orders.AsNoTracking().SingleOrDefaultAsync(item => item.OrderId == id, token);
            if (order is null) return NotFound();

            var lines = await database.OrderDetails.Where(item => item.OrderId == id)
                .GroupBy(item => item.ProductId)
                .OrderBy(group => group.Key)
                .Select(group => new CheckoutLine { ProductId = group.Key, Quantity = group.Sum(item => item.Quantity) })
                .ToListAsync(token);

            // Khóa ngoại xóa chi tiết cùng hóa đơn. Chỉ giao dịch xóa thành công mới hoàn kho và điểm.
            var removed = await database.Orders.Where(item => item.OrderId == id).ExecuteDeleteAsync(token);
            if (removed == 0) return NotFound();

            foreach (var line in lines)
            {
                var restored = await database.Products.Where(item => item.ProductId == line.ProductId &&
                        item.StockQuantity <= int.MaxValue - line.Quantity)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.StockQuantity,
                        item => item.StockQuantity + line.Quantity), token);
                if (restored == 0) return Conflict(new { message = "Hoàn kho sẽ vượt giới hạn tồn kho." });
            }

            if (order.RewardPoints > 0)
            {
                var debited = await database.Customers.Where(item => item.CustomerId == order.CustomerId &&
                        item.RewardPoints >= order.RewardPoints)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.RewardPoints,
                        item => item.RewardPoints - order.RewardPoints), token);
                if (debited == 0)
                {
                    return Conflict(new { message = "Điểm hiện tại của khách hàng thấp hơn số điểm cần thu hồi." });
                }
            }

            await transaction.CommitAsync(token);
            return NoContent();
        }
        catch (Exception error) when (IsWriteConflict(error))
        {
            return Conflict(new { message = "Dữ liệu đang được cập nhật. Vui lòng thử lại." });
        }
    }

    private IQueryable<Order> VisibleOrders() => database.VisibleOrders(User.Identity?.Name, User.IsInRole("Admin"));

    private Task<Order?> FindByCode(string code, CancellationToken token) =>
        database.Orders.AsNoTracking().SingleOrDefaultAsync(order => order.OrderCode == code, token);

    private async Task<ActionResult<Order>> MatchPreviousOrder(Order order, string cashier, int customerId,
        CheckoutLine[] items, CancellationToken token)
    {
        if (order.CashierUsername != cashier || order.CustomerId != customerId)
        {
            return Conflict(new { message = "Mã giao dịch đã được dùng cho hóa đơn khác." });
        }

        var previous = await database.OrderDetails.AsNoTracking().Where(line => line.OrderId == order.OrderId)
            .OrderBy(line => line.ProductId)
            .Select(line => new CheckoutLine { ProductId = line.ProductId, Quantity = line.Quantity }).ToArrayAsync(token);
        return items.SequenceEqual(previous)
            ? Ok(order)
            : Conflict(new { message = "Mã giao dịch đã được dùng với giỏ hàng khác." });
    }

    private static bool IsWriteConflict(Exception error) =>
        (error as MySqlException ?? error.InnerException as MySqlException) is { Number: 1205 or 1213 };
}
