using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AccountTransaction.Api.Models;

public enum TransactionType
{
    Credit,
    Debit,
    Transfer
}

public class TransactionRecord
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    [JsonIgnore]
    public required BankAccount Account { get; set; }

    public TransactionType Type { get; set; }

    public decimal Amount { get; set; }

    public decimal BalanceAfter { get; set; }

    public Guid ReferenceId { get; set; }

    [MaxLength(128)]
    public string? IdempotencyKey { get; set; }

    public DateTimeOffset Timestamp { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}
