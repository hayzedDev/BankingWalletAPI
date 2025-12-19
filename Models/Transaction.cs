using BankingWalletAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace BankingWalletAPI.Models;

/// <summary>
/// Represents a financial transaction
/// </summary>
public class Transaction
{
    [Key]
    [MaxLength(100)]
    public string TransactionId { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [MaxLength(50)]
    public string AccountNumber { get; set; } = string.Empty;

    [Required]
    public TransactionType Type { get; set; }

    [Required]
    public decimal Amount { get; set; }

    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }

    [MaxLength(50)]
    public string? RecipientAccountNumber { get; set; }

    [MaxLength(200)]
    public string? RecipientName { get; set; }

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Reference { get; set; } = string.Empty;

    public TransactionStatus Status { get; set; } = TransactionStatus.Completed;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
