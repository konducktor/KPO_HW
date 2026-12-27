using Microsoft.EntityFrameworkCore;
using PaymentsService.Database;
using PaymentsService.Models;

namespace PaymentsService.UseCases.CreateAccount;

public sealed class CreateAccountUseCase(PaymentsDbContext dbContext)
{
    public async Task<Account?> ExecuteAsync(Guid userId, CancellationToken cancellationToken)
    {
        var account = new Account { Id = Guid.NewGuid(), UserId = userId, Balance = 0 };
        dbContext.Accounts.Add(account);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return account;
        }
        catch (DbUpdateException)
        {
            dbContext.Entry(account).State = EntityState.Detached;
            return null;
        }
    }
}
