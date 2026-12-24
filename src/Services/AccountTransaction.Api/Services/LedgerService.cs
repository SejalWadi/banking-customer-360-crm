using System.Data;
using AccountTransaction.Api.Data;
using AccountTransaction.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AccountTransaction.Api.Services;

public sealed class LedgerOperationException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public sealed record LedgerResult(IReadOnlyList<TransactionRecord> Transactions, bool Replayed);

public class LedgerService(AccountDbContext dbContext)
{
    private const decimal MaximumAmount = 9999999999999999.99m;

    public async Task<LedgerResult> ProcessAsync(
        Guid accountId,
        TransactionRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Length > 128)
        {
            throw new LedgerOperationException(StatusCodes.Status400BadRequest,
                "A non-empty idempotency key of at most 128 characters is required.");
        }

        if (!Enum.IsDefined(request.Type))
        {
            throw new LedgerOperationException(StatusCodes.Status400BadRequest, "The transaction type is invalid.");
        }

        if (request.Amount <= 0 || request.Amount > MaximumAmount
            || decimal.Round(request.Amount, 2) != request.Amount)
        {
            throw new LedgerOperationException(StatusCodes.Status400BadRequest,
                "Amount must be greater than zero and have no more than two decimal places.");
        }

        await using var dbTransaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var priorRecord = await dbContext.Transactions.AsNoTracking()
            .FirstOrDefaultAsync(transaction => transaction.IdempotencyKey == idempotencyKey, cancellationToken);
        if (priorRecord is not null)
        {
            var priorRecords = await dbContext.Transactions.AsNoTracking()
                .Where(transaction => transaction.ReferenceId == priorRecord.ReferenceId)
                .OrderBy(transaction => transaction.Timestamp)
                .ToListAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);
            return new LedgerResult(priorRecords, true);
        }

        var account = await dbContext.Accounts
            .FirstOrDefaultAsync(account => account.Id == accountId, cancellationToken)
            ?? throw new LedgerOperationException(StatusCodes.Status404NotFound, "Account was not found.");
        EnsureActive(account);

        BankAccount? destination = null;
        if (request.Type == TransactionType.Transfer)
        {
            if (request.DestinationAccountId is null || request.DestinationAccountId == accountId)
            {
                throw new LedgerOperationException(StatusCodes.Status400BadRequest,
                    "A different destination account is required for a transfer.");
            }

            destination = await dbContext.Accounts.FirstOrDefaultAsync(
                candidate => candidate.Id == request.DestinationAccountId.Value,
                cancellationToken)
                ?? throw new LedgerOperationException(StatusCodes.Status404NotFound,
                    "Destination account was not found.");
            EnsureActive(destination);
        }
        else if (request.DestinationAccountId is not null)
        {
            throw new LedgerOperationException(StatusCodes.Status400BadRequest,
                "DestinationAccountId is only valid for a transfer.");
        }

        var timestamp = DateTimeOffset.UtcNow;
        var referenceId = Guid.NewGuid();
        var records = new List<TransactionRecord>();

        switch (request.Type)
        {
            case TransactionType.Credit:
                account.Balance = CheckedBalance(account.Balance + request.Amount);
                records.Add(CreateRecord(account, request.Type, request.Amount, referenceId,
                    idempotencyKey, timestamp, request.Description));
                break;
            case TransactionType.Debit:
                EnsureFunds(account, request.Amount);
                account.Balance -= request.Amount;
                records.Add(CreateRecord(account, request.Type, request.Amount, referenceId,
                    idempotencyKey, timestamp, request.Description));
                break;
            case TransactionType.Transfer:
                EnsureFunds(account, request.Amount);
                destination!.Balance = CheckedBalance(destination.Balance + request.Amount);
                account.Balance -= request.Amount;
                records.Add(CreateRecord(account, TransactionType.Transfer, request.Amount, referenceId,
                    idempotencyKey, timestamp,
                    request.Description ?? $"Transfer to {destination.AccountNumber}"));
                records.Add(CreateRecord(destination, TransactionType.Transfer, request.Amount, referenceId,
                    null, timestamp,
                    request.Description ?? $"Transfer from {account.AccountNumber}"));
                break;
        }

        dbContext.Transactions.AddRange(records);
        await dbContext.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);
        return new LedgerResult(records, false);
    }

    private static TransactionRecord CreateRecord(
        BankAccount account,
        TransactionType type,
        decimal amount,
        Guid referenceId,
        string? idempotencyKey,
        DateTimeOffset timestamp,
        string? description) => new()
    {
        Id = Guid.NewGuid(),
        AccountId = account.Id,
        Account = account,
        Type = type,
        Amount = amount,
        BalanceAfter = account.Balance,
        ReferenceId = referenceId,
        IdempotencyKey = idempotencyKey,
        Timestamp = timestamp,
        Description = description
    };

    private static void EnsureActive(BankAccount account)
    {
        if (account.Status != AccountStatus.Active)
        {
            throw new LedgerOperationException(StatusCodes.Status409Conflict, "Account is frozen.");
        }
    }

    private static void EnsureFunds(BankAccount account, decimal amount)
    {
        if (account.Balance < amount)
        {
            throw new LedgerOperationException(StatusCodes.Status409Conflict, "Insufficient funds.");
        }
    }

    private static decimal CheckedBalance(decimal balance)
    {
        if (balance > MaximumAmount)
        {
            throw new LedgerOperationException(StatusCodes.Status409Conflict,
                "The resulting balance exceeds the supported account balance limit.");
        }

        return balance;
    }
}
