using BankingWalletAPI.DTOs;
using BankingWalletAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingWalletAPI.Controllers;

/// <summary>
/// Controller for managing bank accounts
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly BankingService _bankingService;

    public AccountsController(BankingService bankingService)
    {
        _bankingService = bankingService;
    }

    /// <summary>
    /// Create a new account
    /// </summary>
    [HttpPost]
    public ActionResult<AccountDto> CreateAccount([FromBody] CreateAccountDto dto)
    {
        var account = _bankingService.CreateAccount(dto);
        return CreatedAtAction(nameof(GetAccount), new { accountNumber = account!.AccountNumber }, account);
    }

    /// <summary>
    /// Get account details
    /// </summary>
    [HttpGet("{accountNumber}")]
    public ActionResult<AccountDto> GetAccount(string accountNumber)
    {
        var account = _bankingService.GetAccount(accountNumber);
        if (account == null)
        {
            return NotFound(new { message = "Account not found" });
        }
        return Ok(account);
    }

    /// <summary>
    /// Get all accounts
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<AccountDto>> GetAllAccounts()
    {
        var accounts = _bankingService.GetAllAccounts();
        return Ok(accounts);
    }

    /// <summary>
    /// Get account balance
    /// </summary>
    [HttpGet("{accountNumber}/balance")]
    public ActionResult<BalanceDto> GetBalance(string accountNumber)
    {
        var balance = _bankingService.GetBalance(accountNumber);
        if (balance == null)
        {
            return NotFound(new { message = "Account not found" });
        }
        return Ok(balance);
    }
}
