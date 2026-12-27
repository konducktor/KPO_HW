using Microsoft.EntityFrameworkCore;
using OrderService.Database;
using OrderService.Models;

namespace OrderService.UseCases.GetOrders;

public sealed class GetOrdersUseCase(OrdersDbContext dbContext)
{
    public Task<List<Order>> ExecuteAsync(Guid userId, CancellationToken cancellationToken)
    {
        return dbContext.Orders
            .Where(order => order.UserId == userId)
            .ToListAsync(cancellationToken);
    }
}
