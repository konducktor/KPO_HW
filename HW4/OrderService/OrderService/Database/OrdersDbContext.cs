using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Database;

public sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(order => order.Id);
            entity.HasIndex(order => order.UserId);
            entity.Property(order => order.Amount).HasPrecision(18, 2);
            entity.Property(order => order.Description).HasMaxLength(1000).IsRequired();
            entity.Property(order => order.Status).HasConversion<string>().HasMaxLength(20);
            entity.ToTable(table => table.HasCheckConstraint("ck_orders_amount_positive", "\"Amount\" > 0"));
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.HasKey(message => message.Id);
            entity.HasIndex(message => message.OrderId).IsUnique();
            entity.Property(message => message.Payload).IsRequired();
        });
    }
}
