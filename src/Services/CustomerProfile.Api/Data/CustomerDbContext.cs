using CustomerProfile.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerProfile.Api.Data;

public class CustomerDbContext(DbContextOptions<CustomerDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var customers = modelBuilder.Entity<Customer>();
        customers.HasIndex(customer => customer.Email).IsUnique();
        customers.HasData(
            new Customer
            {
                Id = Guid.Parse("d785ce2a-e680-43bb-8434-539c2235f120"),
                FullName = "Avery Johnson",
                Email = "avery.johnson@example.com",
                Phone = "+1-555-0101",
                KycStatus = "Verified",
                Segment = "Premium",
                RelationshipHealthScore = 92,
                CreatedAt = new DateTimeOffset(2025, 1, 15, 0, 0, 0, TimeSpan.Zero)
            },
            new Customer
            {
                Id = Guid.Parse("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"),
                FullName = "Morgan Lee",
                Email = "morgan.lee@example.com",
                Phone = "+1-555-0102",
                KycStatus = "Pending",
                Segment = "Standard",
                RelationshipHealthScore = 68,
                CreatedAt = new DateTimeOffset(2025, 2, 1, 0, 0, 0, TimeSpan.Zero)
            });
    }
}
