using Google.Protobuf;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Contracts.Payments.V1;
using PaymentsService.Database;
using PaymentsService.Models;

namespace PaymentsService.UseCases.ProcessInbox;

public sealed class ProcessInboxUseCase(PaymentsDbContext dbContext)
{
    public async Task<bool> ExecuteNextAsync(CancellationToken cancellationToken)
    {
        var inboxMessage = await dbContext.InboxMessages
            .Where(message => message.ProcessedAt == null)
            .OrderBy(message => message.ReceivedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (inboxMessage is null)
        {
            return false;
        }

        var command = ProcessOrderPayment.Parser.ParseFrom(inboxMessage.Payload);
        if (!Guid.TryParse(command.OrderId, out var orderId)
            || !Guid.TryParse(command.UserId, out var userId)
            || command.AmountMinorUnits <= 0)
        {
            throw new InvalidDataException($"Payment command {inboxMessage.Id} contains invalid order, user, or amount data.");
        }

        var amount = command.AmountMinorUnits / 100m;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var existingPayment = await dbContext.Payments
            .AnyAsync(payment => payment.OrderId == orderId, cancellationToken);

        if (!existingPayment)
        {
            var accountExists = await dbContext.Accounts
                .AnyAsync(account => account.UserId == userId, cancellationToken);

            var updatedCount = accountExists
                ? await dbContext.Accounts
                    .Where(account => account.UserId == userId && account.Balance >= amount)
                    .ExecuteUpdateAsync(
                        setters => setters.SetProperty(account => account.Balance, account => account.Balance - amount),
                        cancellationToken)
                : 0;

            var succeeded = updatedCount == 1;
            var failureReason = succeeded
                ? null
                : accountExists ? "Insufficient balance." : "Account not found.";
            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                UserId = userId,
                Amount = amount,
                Status = succeeded ? PaymentStatus.Succeeded : PaymentStatus.Failed,
                FailureReason = failureReason,
                CreatedAt = DateTimeOffset.UtcNow
            };

            dbContext.Payments.Add(payment);
            var eventId = Guid.NewGuid();
            dbContext.OutboxMessages.Add(new OutboxMessage
            {
                Id = eventId,
                EventType = nameof(OrderPaymentResult),
                Payload = new OrderPaymentResult
                {
                    MessageId = eventId.ToString(),
                    OrderId = orderId.ToString(),
                    UserId = userId.ToString(),
                    AmountMinorUnits = command.AmountMinorUnits,
                    Status = succeeded
                        ? PaymentResultStatus.Succeeded
                        : PaymentResultStatus.Failed,
                    FailureReason = failureReason ?? string.Empty
                }.ToByteArray(),
                CreatedAt = DateTimeOffset.UtcNow
            });
        }

        inboxMessage.ProcessedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}
