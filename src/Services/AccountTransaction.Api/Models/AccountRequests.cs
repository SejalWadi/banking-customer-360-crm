using System.ComponentModel.DataAnnotations;

namespace AccountTransaction.Api.Models;

public sealed class CreateAccountRequest
{
    public required Guid CustomerId { get; init; }

    [Required, MaxLength(34)]
    public required string AccountNumber { get; init; }

    public required AccountType AccountType { get; init; }
}

public sealed class CreateTransactionRequest : TransactionRequest
{
    [MaxLength(128)]
    public string? IdempotencyKey { get; init; }
}

public class TransactionRequest
{
    public required TransactionType Type { get; init; }

    public decimal Amount { get; init; }

    public Guid? DestinationAccountId { get; init; }

    [MaxLength(500)]
    public string? Description { get; init; }
}
