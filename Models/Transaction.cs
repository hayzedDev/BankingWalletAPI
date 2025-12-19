using BankingWalletAPI.Enums;

namespace BankingWalletAPI.Models;

/// <summary>
/// Represents a financial transaction
/// </summary>
public class Transaction
{
    public string TransactionId { get; set; } = Guid.NewGuid().ToString();
    public string AccountNumber { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? RecipientAccountNumber { get; set; }
    public string? RecipientName { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public TransactionStatus Status { get; set; } = TransactionStatus.Completed;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
