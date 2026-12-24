using AccountTransaction.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AccountTransaction.Api.Data;

public class AccountDbContext(DbContextOptions<AccountDbContext> options) : DbContext(options)
{
    public DbSet<BankAccount> Accounts => Set<BankAccount>();

    public DbSet<TransactionRecord> Transactions => Set<TransactionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var accounts = modelBuilder.Entity<BankAccount>();
        accounts.HasIndex(account => account.AccountNumber).IsUnique();
        accounts.Property(account => account.Balance).HasPrecision(18, 2);
        accounts.HasMany(account => account.Transactions)
            .WithOne(transaction => transaction.Account)
            .HasForeignKey(transaction => transaction.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
        accounts.HasData(
            new BankAccount
            {
                Id = Guid.Parse("e61edb6e-d1bb-42a8-9777-744b25bc5f32"),
                CustomerId = Guid.Parse("d785ce2a-e680-43bb-8434-539c2235f120"),
                AccountNumber = "1000000001",
                AccountType = AccountType.Savings,
                Balance = 2500.00m,
                Status = AccountStatus.Active,
                CreatedAt = new DateTimeOffset(2025, 1, 15, 0, 0, 0, TimeSpan.Zero)
            },
            new BankAccount
            {
                Id = Guid.Parse("2aa9a276-e8c9-4649-b62d-af90ed931f63"),
                CustomerId = Guid.Parse("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"),
                AccountNumber = "1000000002",
                AccountType = AccountType.Current,
                Balance = 800.00m,
                Status = AccountStatus.Active,
                CreatedAt = new DateTimeOffset(2025, 2, 1, 0, 0, 0, TimeSpan.Zero)
            });

        var transactions = modelBuilder.Entity<TransactionRecord>();
        transactions.Property(transaction => transaction.Amount).HasPrecision(18, 2);
        transactions.Property(transaction => transaction.BalanceAfter).HasPrecision(18, 2);
        transactions.HasIndex(transaction => transaction.IdempotencyKey)
            .IsUnique()
            .HasFilter("[IdempotencyKey] IS NOT NULL");
        transactions.HasIndex(transaction => transaction.ReferenceId);
    }
}
