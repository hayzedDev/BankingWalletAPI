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
    public async Task<ActionResult<AccountDto>> CreateAccount([FromBody] CreateAccountDto dto)
    {
        var account = await _bankingService.CreateAccount(dto);
        if (account == null)
        {
            return BadRequest(new { message = "Failed to create account" });
        }
        return CreatedAtAction(nameof(GetAccount), new { accountNumber = account.AccountNumber }, account);
    }

    /// <summary>
    /// Get account details
    /// </summary>
    [HttpGet("{accountNumber}")]
    public async Task<ActionResult<AccountDto>> GetAccount(string accountNumber)
    {
        var account = await _bankingService.GetAccount(accountNumber);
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
    public async Task<ActionResult<IEnumerable<AccountDto>>> GetAllAccounts()
    {
        var accounts = await _bankingService.GetAllAccounts();
        return Ok(accounts);
    }

    /// <summary>
    /// Get account balance
    /// </summary>
    [HttpGet("{accountNumber}/balance")]
    public async Task<ActionResult<BalanceDto>> GetBalance(string accountNumber)
    {
        var balance = await _bankingService.GetBalance(accountNumber);
        if (balance == null)
        {
            return NotFound(new { message = "Account not found" });
        }
        return Ok(balance);
    }
}
