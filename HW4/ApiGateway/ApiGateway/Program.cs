var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/orders/openapi/v1.json", "Orders Service API");
    options.SwaggerEndpoint("/payments/openapi/v1.json", "Payments Service API");
});

app.MapReverseProxy();

app.Run();
