using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Database;

namespace PaymentsService.Consumers;

public sealed class OutboxPublisher(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<OutboxPublisher> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var kafkaSettings = configuration.GetSection("Kafka");
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = kafkaSettings["BootstrapServers"],
            Acks = Acks.All,
            EnableIdempotence = true
        };

        using var producer = new ProducerBuilder<string, byte[]>(producerConfig).Build();
        var topic = kafkaSettings["PaymentResultsTopic"];

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
                var message = await dbContext.OutboxMessages
                    .Where(outboxMessage => outboxMessage.PublishedAt == null)
                    .OrderBy(outboxMessage => outboxMessage.CreatedAt)
                    .FirstOrDefaultAsync(stoppingToken);

                if (message is null)
                {
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                    continue;
                }

                await producer.ProduceAsync(topic, new Message<string, byte[]>
                {
                    Key = message.Id.ToString(),
                    Value = message.Payload
                }, stoppingToken);

                message.PublishedAt = DateTimeOffset.UtcNow;
                await dbContext.SaveChangesAsync(stoppingToken);
                logger.LogInformation("Published outbox event {EventId}", message.Id);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to publish an outbox event");
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }
}
