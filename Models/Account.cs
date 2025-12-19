using BankingWalletAPI.Enums;

namespace BankingWalletAPI.Models;

/// <summary>
/// Represents a bank account or wallet
/// </summary>
public class Account
{
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public AccountType AccountType { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public decimal Balance { get; set; } = 0;
    public string Currency { get; set; } = "NGN"; // Nigerian Naira for Sterling Bank!
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}
