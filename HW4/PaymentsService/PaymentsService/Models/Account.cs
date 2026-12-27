namespace PaymentsService.Models;

public sealed class Account
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public decimal Balance { get; set; }
}
