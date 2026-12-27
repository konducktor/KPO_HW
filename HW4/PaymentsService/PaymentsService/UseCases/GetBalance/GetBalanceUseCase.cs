using Microsoft.EntityFrameworkCore;
using PaymentsService.Database;

namespace PaymentsService.UseCases.GetBalance;

public sealed class GetBalanceUseCase(PaymentsDbContext dbContext)
{
    public Task<decimal?> ExecuteAsync(Guid userId, CancellationToken cancellationToken)
    {
        return dbContext.Accounts
            .Where(account => account.UserId == userId)
            .Select(account => (decimal?)account.Balance)
            .SingleOrDefaultAsync(cancellationToken);
    }
}
