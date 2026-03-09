using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Core;
using TodoApi.Data;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/todoapi-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo()
    { 
        Title = "Todo API", 
        Version = "v1",
        Description = "A comprehensive REST API for managing todo items built with .NET Core 8"
    });
    
    var xmlFile = Path.Combine(AppContext.BaseDirectory, "TodoApi.xml");
    if (File.Exists(xmlFile))
        c.IncludeXmlComments(xmlFile);
});

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Server=(localdb)\\mssqllocaldb;Database=TodoApiDb;Trusted_Connection=true;"));

// Add custom services
builder.Services.AddScoped<ITodoService, TodoService>();
// Kafka services (configure Kafka:BootstrapServers and Kafka:Topic in appsettings.json)
var kafkaBootstrap = builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092";
builder.Services.AddSingleton<KafkaMessageHandler>(sp =>
    new KafkaMessageHandler(kafkaBootstrap, sp.GetRequiredService<ILogger<KafkaMessageHandler>>()));
builder.Services.AddHostedService<KafkaBackgroundService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Migrate database
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
    SeedDatabase(dbContext);
}

// Configure middleware
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Todo API v1"));

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

try
{
    Log.Information("Starting Todo API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}

// Seed sample data
static void SeedDatabase(AppDbContext context)
{
    if (!context.TodoItems.Any())
    {
        context.TodoItems.AddRange(
            new() { Title = "Learn .NET Core 8", Description = "Master the latest features", Priority = 2, IsCompleted = false },
            new() { Title = "Build REST API", Description = "Create a production-ready API", Priority = 2, IsCompleted = false },
            new() { Title = "Write Unit Tests", Description = "Achieve 80% code coverage", Priority = 1, IsCompleted = false }
        );
        context.SaveChanges();
    }
}
