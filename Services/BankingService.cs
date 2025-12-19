using BankingWalletAPI.Data;
using BankingWalletAPI.DTOs;
using BankingWalletAPI.Enums;
using BankingWalletAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingWalletAPI.Services;

/// <summary>
/// Service for managing bank accounts and transactions with PostgreSQL database
/// </summary>
public class BankingService
{
    private readonly BankingDbContext _context;
    private readonly ILogger<BankingService> _logger;

    public BankingService(BankingDbContext context, ILogger<BankingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<AccountDto?> CreateAccount(CreateAccountDto dto)
    {
        try
        {
            // Generate unique account number
            var accountNumber = await GenerateAccountNumber();

            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountName = dto.AccountName,
                AccountType = dto.AccountType,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Balance = dto.InitialDeposit,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Accounts.Add(account);

            // Record initial deposit if any
            if (dto.InitialDeposit > 0)
            {
                var transaction = new Transaction
                {
                    TransactionId = Guid.NewGuid().ToString(),
                    AccountNumber = accountNumber,
                    Type = TransactionType.Deposit,
                    Amount = dto.InitialDeposit,
                    BalanceBefore = 0,
                    BalanceAfter = dto.InitialDeposit,
                    Description = "Initial deposit",
                    Reference = GenerateReference(),
                    CreatedAt = DateTime.UtcNow
                };
                _context.Transactions.Add(transaction);
            }

            await _context.SaveChangesAsync();
            return MapToAccountDto(account);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating account");
            return null;
        }
    }

    public async Task<AccountDto?> GetAccount(string accountNumber)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        return account != null ? MapToAccountDto(account) : null;
    }

    public async Task<IEnumerable<AccountDto>> GetAllAccounts()
    {
        var accounts = await _context.Accounts.ToListAsync();
        return accounts.Select(MapToAccountDto).ToList();
    }

    public async Task<BalanceDto?> GetBalance(string accountNumber)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        if (account == null) return null;

        return new BalanceDto
        {
            AccountNumber = account.AccountNumber,
            AccountName = account.AccountName,
            AvailableBalance = account.Balance,
            Currency = account.Currency
        };
    }

    public async Task<(bool Success, string Message, TransactionDto? Transaction)> Deposit(DepositDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == dto.AccountNumber);

            if (account == null)
                return (false, "Account not found", null);

            if (dto.Amount <= 0)
                return (false, "Invalid amount", null);

            var balanceBefore = account.Balance;
            account.Balance += dto.Amount;
            account.UpdatedAt = DateTime.UtcNow;

            var txn = new Transaction
            {
                TransactionId = Guid.NewGuid().ToString(),
                AccountNumber = dto.AccountNumber,
                Type = TransactionType.Deposit,
                Amount = dto.Amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = account.Balance,
                Description = dto.Description,
                Reference = GenerateReference(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Transactions.Add(txn);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "Deposit successful", MapToTransactionDto(txn));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error processing deposit");
            return (false, "An error occurred processing the deposit", null);
        }
    }

    public async Task<(bool Success, string Message, TransactionDto? Transaction)> Withdraw(WithdrawalDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == dto.AccountNumber);

            if (account == null)
                return (false, "Account not found", null);

            if (dto.Amount <= 0)
                return (false, "Invalid amount", null);

            if (account.Balance < dto.Amount)
                return (false, "Insufficient funds", null);

            var balanceBefore = account.Balance;
            account.Balance -= dto.Amount;
            account.UpdatedAt = DateTime.UtcNow;

            var txn = new Transaction
            {
                TransactionId = Guid.NewGuid().ToString(),
                AccountNumber = dto.AccountNumber,
                Type = TransactionType.Withdrawal,
                Amount = dto.Amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = account.Balance,
                Description = dto.Description,
                Reference = GenerateReference(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Transactions.Add(txn);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "Withdrawal successful", MapToTransactionDto(txn));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error processing withdrawal");
            return (false, "An error occurred processing the withdrawal", null);
        }
    }

    public async Task<(bool Success, string Message, TransactionDto? Transaction)> Transfer(TransferDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var fromAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == dto.FromAccountNumber);
            var toAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == dto.ToAccountNumber);

            if (fromAccount == null)
                return (false, "Source account not found", null);

            if (toAccount == null)
                return (false, "Recipient account not found", null);

            if (dto.Amount <= 0)
                return (false, "Invalid amount", null);

            if (fromAccount.Balance < dto.Amount)
                return (false, "Insufficient funds", null);

            // Debit sender
            var balanceBefore = fromAccount.Balance;
            fromAccount.Balance -= dto.Amount;
            fromAccount.UpdatedAt = DateTime.UtcNow;

            // Credit recipient
            toAccount.Balance += dto.Amount;
            toAccount.UpdatedAt = DateTime.UtcNow;

            var reference = GenerateReference();

            // Record transaction for sender
            var txn = new Transaction
            {
                TransactionId = Guid.NewGuid().ToString(),
                AccountNumber = dto.FromAccountNumber,
                Type = TransactionType.Transfer,
                Amount = dto.Amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = fromAccount.Balance,
                RecipientAccountNumber = dto.ToAccountNumber,
                RecipientName = toAccount.AccountName,
                Description = dto.Description,
                Reference = reference,
                CreatedAt = DateTime.UtcNow
            };

            _context.Transactions.Add(txn);

            // Record transaction for recipient
            _context.Transactions.Add(new Transaction
            {
                TransactionId = Guid.NewGuid().ToString(),
                AccountNumber = dto.ToAccountNumber,
                Type = TransactionType.Deposit,
                Amount = dto.Amount,
                BalanceBefore = toAccount.Balance - dto.Amount,
                BalanceAfter = toAccount.Balance,
                Description = $"Transfer from {fromAccount.AccountName}",
                Reference = reference,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "Transfer successful", MapToTransactionDto(txn));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error processing transfer");
            return (false, "An error occurred processing the transfer", null);
        }
    }

    public async Task<IEnumerable<TransactionDto>> GetTransactionHistory(string accountNumber, int limit = 10)
    {
        var transactions = await _context.Transactions
            .Where(t => t.AccountNumber == accountNumber)
            .OrderByDescending(t => t.CreatedAt)
            .Take(limit)
            .ToListAsync();

        return transactions.Select(MapToTransactionDto).ToList();
    }

    private async Task<string> GenerateAccountNumber()
    {
        // Simple account number generation (in real apps, use more sophisticated logic)
        var random = new Random();
        string accountNumber;
        do
        {
            accountNumber = random.Next(1000000000, int.MaxValue).ToString();
        } while (await _context.Accounts.AnyAsync(a => a.AccountNumber == accountNumber));

        return accountNumber;
    }

    private string GenerateReference()
    {
        return $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }

    private AccountDto MapToAccountDto(Account account)
    {
        return new AccountDto
        {
            AccountNumber = account.AccountNumber,
            AccountName = account.AccountName,
            AccountType = account.AccountType,
            Status = account.Status,
            Balance = account.Balance,
            Currency = account.Currency,
            CreatedAt = account.CreatedAt,
            Email = account.Email,
            PhoneNumber = account.PhoneNumber
        };
    }

    private TransactionDto MapToTransactionDto(Transaction transaction)
    {
        return new TransactionDto
        {
            TransactionId = transaction.TransactionId,
            AccountNumber = transaction.AccountNumber,
            Type = transaction.Type,
            Amount = transaction.Amount,
            BalanceBefore = transaction.BalanceBefore,
            BalanceAfter = transaction.BalanceAfter,
            RecipientAccountNumber = transaction.RecipientAccountNumber,
            RecipientName = transaction.RecipientName,
            Description = transaction.Description,
            Reference = transaction.Reference,
            Status = transaction.Status,
            CreatedAt = transaction.CreatedAt
        };
    }
}
