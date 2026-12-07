using FileAnalysis.Analysis;
using FileAnalysis.Analysis.Rules;
using FileAnalysis.Clients;
using FileAnalysis.Data;
using FileAnalysis.ErrorHandling;
using FileAnalysis.Repositories;
using FileAnalysis.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string analysisConnectionString = builder.Configuration.GetConnectionString("AnalysisDatabase")
    ?? throw new InvalidOperationException("Connection string 'AnalysisDatabase' is not set");

string fileStoringBaseUrl = builder.Configuration["FileStoring:BaseUrl"]
    ?? throw new InvalidOperationException("Configuration value 'FileStoring:BaseUrl' is not set");

if (!fileStoringBaseUrl.EndsWith('/'))
{
    fileStoringBaseUrl += "/";
}

builder.Services.AddDbContext<AnalysisDbContext>(options => options.UseNpgsql(analysisConnectionString));

builder.Services.AddHttpClient<IFileStoringClient, FileStoringClient>(httpClient =>
{
    httpClient.BaseAddress = new Uri(fileStoringBaseUrl);
    httpClient.Timeout = TimeSpan.FromSeconds(10);
});

// Порядок регистрации определяет опрядок проверок в репорте, это важная штука
builder.Services.AddSingleton<IBuildRule, NotEmptyRule>();
builder.Services.AddSingleton<IBuildRule, ZipArchiveRule>();
builder.Services.AddSingleton<IBuildRule, SolutionFileRule>();
builder.Services.AddSingleton<IBuildRule, ProjectFileRule>();
builder.Services.AddSingleton<IBuildRule, SourceFileRule>();
builder.Services.AddSingleton<IBuildAnalyzer, BuildAnalyzer>();

builder.Services.AddScoped<IBuildReportRepository, BuildReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddExceptionHandler<StorageUnavailableExceptionHandler>();
builder.Services.AddExceptionHandler<DatabaseUnavailableExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();


var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    AnalysisDbContext dbContext = scope.ServiceProvider.GetRequiredService<AnalysisDbContext>();
    dbContext.Database.EnsureCreated();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapControllers();

app.Run();
