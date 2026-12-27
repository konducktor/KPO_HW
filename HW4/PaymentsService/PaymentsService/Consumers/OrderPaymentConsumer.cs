using Confluent.Kafka;
using Google.Protobuf;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Contracts.Payments.V1;
using PaymentsService.Database;
using PaymentsService.Models;

namespace PaymentsService.Consumers;

public sealed class OrderPaymentConsumer(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<OrderPaymentConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var kafkaSettings = configuration.GetSection("Kafka");
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = kafkaSettings["BootstrapServers"],
            GroupId = kafkaSettings["ConsumerGroupId"],
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false
        };

        using var consumer = new ConsumerBuilder<Ignore, byte[]>(consumerConfig).Build();
        consumer.Subscribe(kafkaSettings["Topic"]);
        logger.LogInformation("Subscribed to Kafka topic {Topic}", kafkaSettings["Topic"]);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);
                await SaveToInboxAsync(result.Message.Value, stoppingToken);
                consumer.Commit(result);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to receive or save an order payment command");
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }

    private async Task SaveToInboxAsync(byte[] payload, CancellationToken cancellationToken)
    {
        var command = ProcessOrderPayment.Parser.ParseFrom(payload);
        if (!Guid.TryParse(command.MessageId, out var messageId))
        {
            throw new InvalidDataException("Payment command has an invalid message_id.");
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        var exists = await dbContext.InboxMessages.AnyAsync(message => message.Id == messageId, cancellationToken);
        if (!exists)
        {
            dbContext.InboxMessages.Add(new InboxMessage
            {
                Id = messageId,
                Payload = payload,
                ReceivedAt = DateTimeOffset.UtcNow
            });

            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // A concurrent duplicate may have inserted this message first.
                dbContext.Entry(dbContext.ChangeTracker.Entries<InboxMessage>().Single().Entity).State = EntityState.Detached;
                if (!await dbContext.InboxMessages.AnyAsync(message => message.Id == messageId, cancellationToken))
                {
                    throw;
                }
            }
        }

        logger.LogInformation("Stored payment command {MessageId} in inbox", messageId);
    }
}
