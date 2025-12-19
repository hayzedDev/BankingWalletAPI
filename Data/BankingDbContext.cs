using BankingWalletAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingWalletAPI.Data;

/// <summary>
/// Database context for Banking & Wallet API
/// </summary>
public class BankingDbContext : DbContext
{
    public BankingDbContext(DbContextOptions<BankingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Account entity
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccountNumber);

            entity.Property(e => e.AccountName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.Balance)
                .HasPrecision(18, 2);

            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValue("NGN");

            entity.HasIndex(e => e.Email);
            entity.HasIndex(e => e.PhoneNumber);
        });

        // Configure Transaction entity
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.Property(e => e.AccountNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Amount)
                .HasPrecision(18, 2);

            entity.Property(e => e.BalanceBefore)
                .HasPrecision(18, 2);

            entity.Property(e => e.BalanceAfter)
                .HasPrecision(18, 2);

            entity.Property(e => e.Reference)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.HasIndex(e => e.AccountNumber);
            entity.HasIndex(e => e.Reference).IsUnique();
            entity.HasIndex(e => e.CreatedAt);
        });

        // Seed initial data
        modelBuilder.Entity<Account>().HasData(
            new Account
            {
                AccountNumber = "1234567890",
                AccountName = "Adebayo Johnson",
                AccountType = Enums.AccountType.Savings,
                Status = Enums.AccountStatus.Active,
                Balance = 50000.00m,
                Email = "adebayo.j@gmail.com",
                PhoneNumber = "+2348012345678",
                Currency = "NGN",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Account
            {
                AccountNumber = "0987654321",
                AccountName = "Chioma Okafor",
                AccountType = Enums.AccountType.Current,
                Status = Enums.AccountStatus.Active,
                Balance = 150000.00m,
                Email = "chioma.okafor@yahoo.com",
                PhoneNumber = "+2348087654321",
                Currency = "NGN",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
