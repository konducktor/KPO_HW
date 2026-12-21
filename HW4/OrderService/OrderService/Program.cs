using Microsoft.EntityFrameworkCore;
using OrderService.Consumers;
using OrderService.Database;
using OrderService.Models;
using OrderService.UseCases.CreateOrder;
using OrderService.UseCases.GetOrder;
using OrderService.UseCases.GetOrders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Servers = [new() { Url = "/orders" }];
        return Task.CompletedTask;
    });
});
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("OrdersDatabase")));
builder.Services.AddScoped<CreateOrderUseCase>();
builder.Services.AddScoped<GetOrdersUseCase>();
builder.Services.AddScoped<GetOrderUseCase>();
builder.Services.AddHostedService<OutboxPublisher>();
builder.Services.AddHostedService<PaymentResultConsumer>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/orders", async (
    CreateOrderRequest request,
    CreateOrderUseCase useCase,
    CancellationToken cancellationToken) =>
{
    if (request.UserId == Guid.Empty
        || request.Amount <= 0
        || request.Amount > 9999999999999999.99m
        || request.Amount != decimal.Round(request.Amount, 2)
        || string.IsNullOrWhiteSpace(request.Description)
        || request.Description.Length > 1000)
    {
        return Results.BadRequest("Provide a user_id, a positive amount with at most two decimal places, and a description up to 1000 characters.");
    }

    var order = await useCase.ExecuteAsync(
        request.UserId,
        request.Amount,
        request.Description,
        cancellationToken);

    return Results.Accepted($"/orders/{order.Id}?userId={order.UserId}", ToResponse(order));
});

app.MapGet("/orders", async (
    Guid userId,
    GetOrdersUseCase useCase,
    CancellationToken cancellationToken) =>
{
    if (userId == Guid.Empty)
    {
        return Results.BadRequest("user_id must be a non-empty GUID.");
    }

    var orders = await useCase.ExecuteAsync(userId, cancellationToken);
    return Results.Ok(orders.Select(ToResponse));
});

app.MapGet("/orders/{orderId:guid}", async (
    Guid orderId,
    Guid userId,
    GetOrderUseCase useCase,
    CancellationToken cancellationToken) =>
{
    if (userId == Guid.Empty)
    {
        return Results.BadRequest("user_id must be a non-empty GUID.");
    }

    var order = await useCase.ExecuteAsync(orderId, userId, cancellationToken);
    return order is null ? Results.NotFound() : Results.Ok(ToResponse(order));
});

app.Run();

static OrderResponse ToResponse(Order order)
{
    var status = order.Status switch
    {
        OrderStatus.New => "NEW",
        OrderStatus.Finished => "FINISHED",
        OrderStatus.Cancelled => "CANCELLED",
        _ => throw new ArgumentOutOfRangeException(nameof(order.Status))
    };

    return new OrderResponse(order.Id, order.UserId, order.Amount, order.Description, status);
}

internal sealed record CreateOrderRequest(Guid UserId, decimal Amount, string Description);

internal sealed record OrderResponse(Guid Id, Guid UserId, decimal Amount, string Description, string Status);
