using Confluent.Kafka;
using Google.Protobuf;
using Microsoft.EntityFrameworkCore;
using OrderService.Database;
using OrderService.Models;
using PaymentsService.Contracts.Payments.V1;

namespace OrderService.Consumers;

public sealed class PaymentResultConsumer(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<PaymentResultConsumer> logger) : BackgroundService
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
        consumer.Subscribe(kafkaSettings["PaymentResultsTopic"]);
        logger.LogInformation("Subscribed to Kafka topic {Topic}", kafkaSettings["PaymentResultsTopic"]);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);
                try
                {
                    await ApplyPaymentResultAsync(result.Message.Value, stoppingToken);
                    consumer.Commit(result);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    logger.LogError(exception, "Failed to apply payment result at {Offset}", result.TopicPartitionOffset);
                    consumer.Seek(result.TopicPartitionOffset);
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to apply an order payment result");
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }

    private async Task ApplyPaymentResultAsync(byte[] payload, CancellationToken cancellationToken)
    {
        var paymentResult = OrderPaymentResult.Parser.ParseFrom(payload);
        if (!Guid.TryParse(paymentResult.OrderId, out var orderId)
            || !Guid.TryParse(paymentResult.UserId, out var userId))
        {
            throw new InvalidDataException("Payment result has an invalid order_id or user_id.");
        }

        var status = paymentResult.Status switch
        {
            PaymentResultStatus.Succeeded => OrderStatus.Finished,
            PaymentResultStatus.Failed => OrderStatus.Cancelled,
            _ => throw new InvalidDataException("Payment result has an unknown status.")
        };

        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
        var updatedCount = await dbContext.Orders
            .Where(order => order.Id == orderId && order.UserId == userId && order.Status == OrderStatus.New)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(order => order.Status, status),
                cancellationToken);

        if (updatedCount == 0)
        {
            var orderExists = await dbContext.Orders
                .AnyAsync(order => order.Id == orderId && order.UserId == userId, cancellationToken);
            if (!orderExists)
            {
                throw new InvalidOperationException($"Order {orderId} was not found for its payment result.");
            }
        }

        logger.LogInformation("Applied payment status {Status} to order {OrderId}", status, orderId);
    }
}
