using BankingWalletAPI.DTOs;
using BankingWalletAPI.Enums;
using BankingWalletAPI.Models;

namespace BankingWalletAPI.Services;

/// <summary>
/// Service for managing bank accounts and transactions
/// </summary>
public class BankingService
{
    private readonly List<Account> _accounts = new();
    private readonly List<Transaction> _transactions = new();
    private readonly object _lock = new();

    public BankingService()
    {
        SeedData();
    }

    private void SeedData()
    {
        // Create sample accounts
        _accounts.AddRange(new[]
        {
            new Account
            {
                AccountNumber = "1234567890",
                AccountName = "Adebayo Johnson",
                AccountType = AccountType.Savings,
                Balance = 50000.00m,
                Email = "adebayo.j@gmail.com",
                PhoneNumber = "+2348012345678"
            },
            new Account
            {
                AccountNumber = "0987654321",
                AccountName = "Chioma Okafor",
                AccountType = AccountType.Current,
                Balance = 150000.00m,
                Email = "chioma.okafor@yahoo.com",
                PhoneNumber = "+2348087654321"
            }
        });
    }

    public AccountDto? CreateAccount(CreateAccountDto dto)
    {
        lock (_lock)
        {
            // Generate unique account number
            var accountNumber = GenerateAccountNumber();

            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountName = dto.AccountName,
                AccountType = dto.AccountType,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Balance = dto.InitialDeposit
            };

            _accounts.Add(account);

            // Record initial deposit if any
            if (dto.InitialDeposit > 0)
            {
                var transaction = new Transaction
                {
                    AccountNumber = accountNumber,
                    Type = TransactionType.Deposit,
                    Amount = dto.InitialDeposit,
                    BalanceBefore = 0,
                    BalanceAfter = dto.InitialDeposit,
                    Description = "Initial deposit",
                    Reference = GenerateReference()
                };
                _transactions.Add(transaction);
            }

            return MapToAccountDto(account);
        }
    }

    public AccountDto? GetAccount(string accountNumber)
    {
        var account = _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
        return account != null ? MapToAccountDto(account) : null;
    }

    public IEnumerable<AccountDto> GetAllAccounts()
    {
        return _accounts.Select(MapToAccountDto).ToList();
    }

    public BalanceDto? GetBalance(string accountNumber)
    {
        var account = _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
        if (account == null) return null;

        return new BalanceDto
        {
            AccountNumber = account.AccountNumber,
            AccountName = account.AccountName,
            AvailableBalance = account.Balance,
            Currency = account.Currency
        };
    }

    public (bool Success, string Message, TransactionDto? Transaction) Deposit(DepositDto dto)
    {
        lock (_lock)
        {
            var account = _accounts.FirstOrDefault(a => a.AccountNumber == dto.AccountNumber);
            if (account == null)
                return (false, "Account not found", null);

            if (dto.Amount <= 0)
                return (false, "Invalid amount", null);

            var balanceBefore = account.Balance;
            account.Balance += dto.Amount;
            account.UpdatedAt = DateTime.UtcNow;

            var transaction = new Transaction
            {
                AccountNumber = dto.AccountNumber,
                Type = TransactionType.Deposit,
                Amount = dto.Amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = account.Balance,
                Description = dto.Description,
                Reference = GenerateReference()
            };

            _transactions.Add(transaction);

            return (true, "Deposit successful", MapToTransactionDto(transaction));
        }
    }

    public (bool Success, string Message, TransactionDto? Transaction) Withdraw(WithdrawalDto dto)
    {
        lock (_lock)
        {
            var account = _accounts.FirstOrDefault(a => a.AccountNumber == dto.AccountNumber);
            if (account == null)
                return (false, "Account not found", null);

            if (dto.Amount <= 0)
                return (false, "Invalid amount", null);

            if (account.Balance < dto.Amount)
                return (false, "Insufficient funds", null);

            var balanceBefore = account.Balance;
            account.Balance -= dto.Amount;
            account.UpdatedAt = DateTime.UtcNow;

            var transaction = new Transaction
            {
                AccountNumber = dto.AccountNumber,
                Type = TransactionType.Withdrawal,
                Amount = dto.Amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = account.Balance,
                Description = dto.Description,
                Reference = GenerateReference()
            };

            _transactions.Add(transaction);

            return (true, "Withdrawal successful", MapToTransactionDto(transaction));
        }
    }

    public (bool Success, string Message, TransactionDto? Transaction) Transfer(TransferDto dto)
    {
        lock (_lock)
        {
            var fromAccount = _accounts.FirstOrDefault(a => a.AccountNumber == dto.FromAccountNumber);
            var toAccount = _accounts.FirstOrDefault(a => a.AccountNumber == dto.ToAccountNumber);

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
            var transaction = new Transaction
            {
                AccountNumber = dto.FromAccountNumber,
                Type = TransactionType.Transfer,
                Amount = dto.Amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = fromAccount.Balance,
                RecipientAccountNumber = dto.ToAccountNumber,
                RecipientName = toAccount.AccountName,
                Description = dto.Description,
                Reference = reference
            };

            _transactions.Add(transaction);

            // Record transaction for recipient
            _transactions.Add(new Transaction
            {
                AccountNumber = dto.ToAccountNumber,
                Type = TransactionType.Deposit,
                Amount = dto.Amount,
                BalanceBefore = toAccount.Balance - dto.Amount,
                BalanceAfter = toAccount.Balance,
                Description = $"Transfer from {fromAccount.AccountName}",
                Reference = reference
            });

            return (true, "Transfer successful", MapToTransactionDto(transaction));
        }
    }

    public IEnumerable<TransactionDto> GetTransactionHistory(string accountNumber, int limit = 10)
    {
        return _transactions
            .Where(t => t.AccountNumber == accountNumber)
            .OrderByDescending(t => t.CreatedAt)
            .Take(limit)
            .Select(MapToTransactionDto)
            .ToList();
    }

    private string GenerateAccountNumber()
    {
        // Simple account number generation (in real apps, use more sophisticated logic)
        var random = new Random();
        string accountNumber;
        do
        {
            accountNumber = random.Next(1000000000, int.MaxValue).ToString();
        } while (_accounts.Any(a => a.AccountNumber == accountNumber));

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
