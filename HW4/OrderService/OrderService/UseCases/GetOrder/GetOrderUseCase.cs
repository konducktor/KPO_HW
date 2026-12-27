using Microsoft.EntityFrameworkCore;
using OrderService.Database;
using OrderService.Models;

namespace OrderService.UseCases.GetOrder;

public sealed class GetOrderUseCase(OrdersDbContext dbContext)
{
    public Task<Order?> ExecuteAsync(Guid orderId, Guid userId, CancellationToken cancellationToken)
    {
        return dbContext.Orders
            .SingleOrDefaultAsync(
                order => order.Id == orderId && order.UserId == userId,
                cancellationToken);
    }
}
