namespace BankingWalletAPI.Enums;

/// <summary>
/// Types of accounts in the system
/// </summary>
public enum AccountType
{
    Savings,
    Current,
    Wallet
}

/// <summary>
/// Status of an account
/// </summary>
public enum AccountStatus
{
    Active,
    Inactive,
    Suspended,
    Closed
}

/// <summary>
/// Types of transactions
/// </summary>
public enum TransactionType
{
    Deposit,
    Withdrawal,
    Transfer
}

/// <summary>
/// Status of a transaction
/// </summary>
public enum TransactionStatus
{
    Pending,
    Completed,
    Failed,
    Reversed
}
