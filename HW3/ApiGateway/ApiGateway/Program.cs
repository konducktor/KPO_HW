using ApiGateway.Clients;
using ApiGateway.ErrorHandling;
using ApiGateway.Rendering;
using ApiGateway.Services;

var builder = WebApplication.CreateBuilder(args);

Uri fileStoringBaseAddress = ReadServiceBaseAddress(builder.Configuration, "FileStoring:BaseUrl");
Uri fileAnalysisBaseAddress = ReadServiceBaseAddress(builder.Configuration, "FileAnalysis:BaseUrl");

builder.Services.AddHttpClient<IFileStoringClient, FileStoringClient>(httpClient =>
{
    httpClient.BaseAddress = fileStoringBaseAddress;
    httpClient.Timeout = TimeSpan.FromSeconds(30);
});

// Longer than FileAnalysis' own 10s timeout to FileStoring, so its error response can reach us
builder.Services.AddHttpClient<IFileAnalysisClient, FileAnalysisClient>(httpClient =>
{
    httpClient.BaseAddress = fileAnalysisBaseAddress;
    httpClient.Timeout = TimeSpan.FromSeconds(20);
});

builder.Services.AddScoped<ISubmissionService, SubmissionService>();
builder.Services.AddSingleton<IReportsHtmlRenderer, ReportsHtmlRenderer>();

builder.Services.AddExceptionHandler<AnalysisFailedExceptionHandler>();
builder.Services.AddExceptionHandler<ServiceUnavailableExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddOpenApi();


var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "API Gateway v1"));

app.MapControllers();

app.Run();


static Uri ReadServiceBaseAddress(IConfiguration configuration, string configurationKey)
{
    string? baseUrl = configuration[configurationKey];
    if (string.IsNullOrWhiteSpace(baseUrl))
    {
        throw new InvalidOperationException($"Configuration value '{configurationKey}' is not set");
    }

    if (!baseUrl.EndsWith('/'))
    {
        baseUrl += "/";
    }

    return new Uri(baseUrl);
}
