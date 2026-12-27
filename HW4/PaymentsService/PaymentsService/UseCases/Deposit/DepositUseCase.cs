using Microsoft.EntityFrameworkCore;
using PaymentsService.Database;

namespace PaymentsService.UseCases.Deposit;

public sealed class DepositUseCase(PaymentsDbContext dbContext)
{
    public async Task<bool> ExecuteAsync(Guid userId, decimal amount, CancellationToken cancellationToken)
    {
        if (amount <= 0)
        {
            return false;
        }

        var updatedCount = await dbContext.Accounts
            .Where(account => account.UserId == userId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(account => account.Balance, account => account.Balance + amount),
                cancellationToken);

        return updatedCount == 1;
    }
}
