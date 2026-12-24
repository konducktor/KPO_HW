using Microsoft.EntityFrameworkCore;
using PaymentsService.Models;

namespace PaymentsService.Database;

public sealed class PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(account => account.Id);
            entity.HasIndex(account => account.UserId).IsUnique();
            entity.Property(account => account.Balance).HasPrecision(18, 2);
            entity.ToTable(table => table.HasCheckConstraint("ck_accounts_balance_nonnegative", "\"Balance\" >= 0"));
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(payment => payment.Id);
            entity.HasIndex(payment => payment.OrderId).IsUnique();
            entity.Property(payment => payment.Amount).HasPrecision(18, 2);
            entity.Property(payment => payment.Status).HasConversion<string>();
            entity.Property(payment => payment.FailureReason).HasMaxLength(500);
            entity.ToTable(table => table.HasCheckConstraint("ck_payments_amount_positive", "\"Amount\" > 0"));
        });

        modelBuilder.Entity<InboxMessage>(entity =>
        {
            entity.HasKey(message => message.Id);
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.HasKey(message => message.Id);
            entity.Property(message => message.EventType).HasMaxLength(200);
        });
    }
}
