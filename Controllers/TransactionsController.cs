using BankingWalletAPI.DTOs;
using BankingWalletAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingWalletAPI.Controllers;

/// <summary>
/// Controller for managing transactions
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly BankingService _bankingService;

    public TransactionsController(BankingService bankingService)
    {
        _bankingService = bankingService;
    }

    /// <summary>
    /// Deposit funds into an account
    /// </summary>
    [HttpPost("deposit")]
    public async Task<ActionResult<TransactionDto>> Deposit([FromBody] DepositDto dto)
    {
        var result = await _bankingService.Deposit(dto);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new
        {
            message = result.Message,
            transaction = result.Transaction
        });
    }

    /// <summary>
    /// Withdraw funds from an account
    /// </summary>
    [HttpPost("withdraw")]
    public async Task<ActionResult<TransactionDto>> Withdraw([FromBody] WithdrawalDto dto)
    {
        var result = await _bankingService.Withdraw(dto);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new
        {
            message = result.Message,
            transaction = result.Transaction
        });
    }

    /// <summary>
    /// Transfer funds between accounts
    /// </summary>
    [HttpPost("transfer")]
    public async Task<ActionResult<TransactionDto>> Transfer([FromBody] TransferDto dto)
    {
        var result = await _bankingService.Transfer(dto);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new
        {
            message = result.Message,
            transaction = result.Transaction
        });
    }

    /// <summary>
    /// Get transaction history for an account
    /// </summary>
    [HttpGet("history/{accountNumber}")]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetHistory(string accountNumber, [FromQuery] int limit = 10)
    {
        var transactions = await _bankingService.GetTransactionHistory(accountNumber, limit);
        return Ok(transactions);
    }
}
