namespace OrderService.Models;

public sealed class OutboxMessage
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public byte[] Payload { get; set; } = [];

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? PublishedAt { get; set; }
}
