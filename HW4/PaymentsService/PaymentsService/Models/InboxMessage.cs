namespace PaymentsService.Models;

public sealed class InboxMessage
{
    public Guid Id { get; set; }

    public byte[] Payload { get; set; } = [];

    public DateTimeOffset ReceivedAt { get; set; }

    public DateTimeOffset? ProcessedAt { get; set; }
}
