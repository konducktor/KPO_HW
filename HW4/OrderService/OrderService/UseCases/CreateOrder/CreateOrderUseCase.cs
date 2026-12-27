using Google.Protobuf;
using Microsoft.EntityFrameworkCore;
using OrderService.Database;
using OrderService.Models;
using PaymentsService.Contracts.Payments.V1;

namespace OrderService.UseCases.CreateOrder;

public sealed class CreateOrderUseCase(OrdersDbContext dbContext)
{
    public async Task<Order> ExecuteAsync(
        Guid userId,
        decimal amount,
        string description,
        CancellationToken cancellationToken)
    {
        var orderId = Guid.NewGuid();
        var messageId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            UserId = userId,
            Amount = amount,
            Description = description,
            Status = OrderStatus.New
        };
        var paymentCommand = new ProcessOrderPayment
        {
            MessageId = messageId.ToString(),
            OrderId = orderId.ToString(),
            UserId = userId.ToString(),
            AmountMinorUnits = decimal.ToInt64(amount * 100)
        };

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        dbContext.Orders.Add(order);
        dbContext.OutboxMessages.Add(new OutboxMessage
        {
            Id = messageId,
            OrderId = orderId,
            Payload = paymentCommand.ToByteArray(),
            CreatedAt = DateTimeOffset.UtcNow
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return order;
    }
}
