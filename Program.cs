using BankingWalletAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Register Banking Service
builder.Services.AddSingleton<BankingService>();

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
            Name = "Hayzed Dev",
            Email = "hayzeddev@example.com"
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
