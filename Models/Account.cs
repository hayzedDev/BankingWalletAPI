using BankingWalletAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace BankingWalletAPI.Models;

/// <summary>
/// Represents a bank account or wallet
/// </summary>
public class Account
{
    [Key]
    [MaxLength(50)]
    public string AccountNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string AccountName { get; set; } = string.Empty;

    [Required]
    public AccountType AccountType { get; set; }

    public AccountStatus Status { get; set; } = AccountStatus.Active;

    [Required]
    public decimal Balance { get; set; } = 0;

    [MaxLength(3)]
    public string Currency { get; set; } = "NGN"; // Nigerian Naira for Sterling Bank!

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;
}
