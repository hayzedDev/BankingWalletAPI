using BankingWalletAPI.Data;
using BankingWalletAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Check if running on Render or other cloud platforms (they provide DATABASE_URL)
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
if (!string.IsNullOrEmpty(databaseUrl))
{
    // Parse Render's DATABASE_URL format: postgres://user:pass@host:port/dbname
    var uri = new Uri(databaseUrl);
    var username = uri.UserInfo.Split(':')[0];
    var password = uri.UserInfo.Split(':')[1];
    connectionString = $"Host={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.Trim('/')};Username={username};Password={password};SSL Mode=Require;Trust Server Certificate=true";
}

builder.Services.AddDbContext<BankingDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register Banking Service (Scoped instead of Singleton for DB operations)
builder.Services.AddScoped<BankingService>();

// Add Swagger for API documentation
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Banking & Wallet API",
        Version = "v1",
        Description = "A comprehensive digital banking and wallet management API with account management, deposits, withdrawals, and transfers",
        Contact = new()
        {
            Name = "HayzedDev",
            Email = "azeezade04@gmail.com"
        }
    });
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Auto-migrate database on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<BankingDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

// Configure the HTTP request pipeline
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Banking & Wallet API V1");
    options.RoutePrefix = string.Empty; // Makes Swagger UI the default page
});

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Welcome endpoint
app.MapGet("/api", () => new
{
    message = "Welcome to Banking & Wallet API",
    version = "1.0",
    documentation = "/swagger",
    endpoints = new
    {
        accounts = "/api/accounts",
        transactions = "/api/transactions"
    },
    features = new[]
    {
        "Create Account",
        "Check Balance",
        "Deposit Funds",
        "Withdraw Funds",
        "Transfer Money",
        "Transaction History"
    }
}).WithTags("Info");

app.Run();
