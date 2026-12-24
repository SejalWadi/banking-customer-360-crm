using AccountTransaction.Api.Data;
using AccountTransaction.Api.Models;
using AccountTransaction.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccountTransaction.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/accounts")]
public class AccountsController(AccountDbContext dbContext, LedgerService ledgerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BankAccount>>> GetAccounts(
        [FromQuery] Guid? customerId,
        CancellationToken cancellationToken)
    {
        var accounts = dbContext.Accounts.AsNoTracking();
        if (customerId.HasValue)
        {
            accounts = accounts.Where(account => account.CustomerId == customerId.Value);
        }

        return Ok(await accounts.OrderBy(account => account.AccountNumber)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BankAccount>> GetAccount(Guid id, CancellationToken cancellationToken)
    {
        var account = await dbContext.Accounts.AsNoTracking()
            .FirstOrDefaultAsync(account => account.Id == id, cancellationToken);
        return account is null ? NotFound() : Ok(account);
    }

    [HttpPost]
    public async Task<ActionResult<BankAccount>> CreateAccount(
        [FromBody] CreateAccountRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.AccountType))
        {
            return BadRequest(new { message = "The account type is invalid." });
        }

        if (await dbContext.Accounts.AnyAsync(
                account => account.AccountNumber == request.AccountNumber,
                cancellationToken))
        {
            return Conflict(new { message = "An account with this account number already exists." });
        }

        var account = new BankAccount
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            AccountNumber = request.AccountNumber,
            AccountType = request.AccountType,
            Balance = 0m,
            Status = AccountStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
        dbContext.Accounts.Add(account);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
    }

    [HttpPost("{id:guid}/transactions")]
    public async Task<ActionResult<IReadOnlyList<TransactionRecord>>> CreateTransaction(
        Guid id,
        [FromBody] CreateTransactionRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var effectiveKey = idempotencyKey ?? request.IdempotencyKey;
        if (string.IsNullOrWhiteSpace(effectiveKey))
        {
            return BadRequest(new { message = "Supply an Idempotency-Key header or idempotencyKey in the request body." });
        }

        try
        {
            var result = await ledgerService.ProcessAsync(id, request, effectiveKey, cancellationToken);
            return Ok(result.Transactions);
        }
        catch (LedgerOperationException exception)
        {
            return StatusCode(exception.StatusCode, new { message = exception.Message });
        }
    }

    [HttpGet("{id:guid}/transactions")]
    public async Task<ActionResult<IReadOnlyList<TransactionRecord>>> GetTransactions(
        Guid id,
        [FromQuery] string? q,
        CancellationToken cancellationToken)
    {
        var accountExists = await dbContext.Accounts.AnyAsync(account => account.Id == id, cancellationToken);
        if (!accountExists)
        {
            return NotFound();
        }

        var transactions = dbContext.Transactions.AsNoTracking()
            .Where(transaction => transaction.AccountId == id);
        if (!string.IsNullOrWhiteSpace(q))
        {
            if (Guid.TryParse(q, out var referenceId))
            {
                transactions = transactions.Where(transaction =>
                    transaction.ReferenceId == referenceId || transaction.Id == referenceId);
            }
            else
            {
                transactions = transactions.Where(transaction =>
                    (transaction.Description != null && transaction.Description.Contains(q))
                    || (transaction.IdempotencyKey != null && transaction.IdempotencyKey.Contains(q)));
            }
        }

        return Ok(await transactions.OrderByDescending(transaction => transaction.Timestamp)
            .ToListAsync(cancellationToken));
    }
}
