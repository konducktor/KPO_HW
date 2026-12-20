using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using OrderService.Database;

namespace OrderService.Consumers;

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
        var topic = kafkaSettings["PaymentRequestsTopic"];

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
                var outboxMessage = await dbContext.OutboxMessages
                    .Where(message => message.PublishedAt == null)
                    .OrderBy(message => message.CreatedAt)
                    .FirstOrDefaultAsync(stoppingToken);

                if (outboxMessage is null)
                {
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                    continue;
                }

                await producer.ProduceAsync(topic, new Message<string, byte[]>
                {
                    Key = outboxMessage.OrderId.ToString(),
                    Value = outboxMessage.Payload
                }, stoppingToken);

                outboxMessage.PublishedAt = DateTimeOffset.UtcNow;
                await dbContext.SaveChangesAsync(stoppingToken);
                logger.LogInformation("Published payment command for order {OrderId}", outboxMessage.OrderId);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to publish an order payment command");
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }
}
