using System.ComponentModel.DataAnnotations;

namespace AccountTransaction.Api.Models;

public enum AccountType
{
    Savings,
    Current
}

public enum AccountStatus
{
    Active,
    Frozen
}

public class BankAccount
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    [Required, MaxLength(34)]
    public required string AccountNumber { get; set; }

    public AccountType AccountType { get; set; }

    public decimal Balance { get; set; }

    public AccountStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<TransactionRecord> Transactions { get; } = new List<TransactionRecord>();
}
