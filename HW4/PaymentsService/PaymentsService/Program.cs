using Microsoft.EntityFrameworkCore;
using PaymentsService.Database;
using PaymentsService.Consumers;
using PaymentsService.UseCases.CreateAccount;
using PaymentsService.UseCases.Deposit;
using PaymentsService.UseCases.GetBalance;
using PaymentsService.UseCases.ProcessInbox;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Servers = [new() { Url = "/payments" }];
        return Task.CompletedTask;
    });
});
builder.Services.AddDbContext<PaymentsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PaymentsDatabase")));
builder.Services.AddScoped<CreateAccountUseCase>();
builder.Services.AddScoped<DepositUseCase>();
builder.Services.AddScoped<GetBalanceUseCase>();
builder.Services.AddScoped<ProcessInboxUseCase>();
builder.Services.AddHostedService<OrderPaymentConsumer>();
builder.Services.AddHostedService<InboxProcessor>();
builder.Services.AddHostedService<OutboxPublisher>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/accounts", async (
    CreateAccountRequest request,
    CreateAccountUseCase useCase,
    CancellationToken cancellationToken) =>
{
    if (request.UserId == Guid.Empty)
    {
        return Results.BadRequest("user_id must be a non-empty GUID.");
    }

    var account = await useCase.ExecuteAsync(request.UserId, cancellationToken);
    return account is null
        ? Results.Conflict("An account already exists for this user.")
        : Results.Created($"/accounts/{account.UserId}", account);
});

app.MapPost("/accounts/{userId:guid}/deposits", async (
    Guid userId,
    DepositRequest request,
    DepositUseCase useCase,
    CancellationToken cancellationToken) =>
{
    if (userId == Guid.Empty || request.Amount <= 0)
    {
        return Results.BadRequest("user_id must be non-empty and amount must be greater than zero.");
    }

    var deposited = await useCase.ExecuteAsync(userId, request.Amount, cancellationToken);
    return deposited ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/accounts/{userId:guid}/balance", async (
    Guid userId,
    GetBalanceUseCase useCase,
    CancellationToken cancellationToken) =>
{
    if (userId == Guid.Empty)
    {
        return Results.BadRequest("user_id must be a non-empty GUID.");
    }

    var balance = await useCase.ExecuteAsync(userId, cancellationToken);
    return balance is null ? Results.NotFound() : Results.Ok(new BalanceResponse(userId, balance.Value));
});

app.Run();

internal sealed record CreateAccountRequest(Guid UserId);

internal sealed record DepositRequest(decimal Amount);

internal sealed record BalanceResponse(Guid UserId, decimal Balance);
