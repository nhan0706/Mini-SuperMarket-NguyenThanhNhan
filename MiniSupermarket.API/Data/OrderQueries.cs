using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

internal static class OrderQueries
{
    internal static IQueryable<Order> VisibleOrders(this SupermarketDbContext database, string? username, bool isAdmin)
    {
        return database.Orders.AsNoTracking()
            .Where(order => isAdmin || order.CashierUsername == username);
    }
}
