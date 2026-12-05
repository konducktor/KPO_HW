using FileStoring.Data;
using FileStoring.ErrorHandling;
using FileStoring.Repositories;
using FileStoring.Services;
using FileStoring.Storage;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string storageConnectionString = builder.Configuration.GetConnectionString("StorageDatabase")
    ?? throw new InvalidOperationException("Connection string 'StorageDatabase' is not set");

builder.Services.AddDbContext<StorageDbContext>(options => options.UseNpgsql(storageConnectionString));

builder.Services.AddSingleton<IFileStorage, LocalDiskFileStorage>();
builder.Services.AddScoped<IArtifactRepository, ArtifactRepository>();
builder.Services.AddScoped<IArtifactService, ArtifactService>();

builder.Services.AddExceptionHandler<DatabaseUnavailableExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();


var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    StorageDbContext dbContext = scope.ServiceProvider.GetRequiredService<StorageDbContext>();
    dbContext.Database.EnsureCreated();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapControllers();

app.Run();
