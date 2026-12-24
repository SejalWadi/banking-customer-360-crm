using ComplaintManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ComplaintManagement.Api.Data;

public class ComplaintDbContext(DbContextOptions<ComplaintDbContext> options) : DbContext(options)
{
    public DbSet<ComplaintTicket> Complaints => Set<ComplaintTicket>();

    public DbSet<ComplaintAuditLog> AuditLogs => Set<ComplaintAuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var complaints = modelBuilder.Entity<ComplaintTicket>();
        complaints.HasIndex(complaint => complaint.TicketNumber).IsUnique();
        complaints.HasMany(complaint => complaint.AuditLogs)
            .WithOne(log => log.Complaint)
            .HasForeignKey(log => log.ComplaintId)
            .OnDelete(DeleteBehavior.Cascade);
        complaints.HasData(
            new ComplaintTicket
            {
                Id = Guid.Parse("68f09e15-5305-47ed-b51b-a09c9094bf41"),
                TicketNumber = "CMP-20261220-0001",
                CustomerId = Guid.Parse("d785ce2a-e680-43bb-8434-539c2235f120"),
                Category = "Card services",
                Subject = "Card payment dispute",
                Description = "Customer reports an unrecognized card payment and requests an investigation.",
                Priority = ComplaintPriority.High,
                Status = ComplaintStatus.Open,
                AssignedTo = "Support Team A",
                SlaDueAt = new DateTimeOffset(2026, 12, 23, 18, 0, 0, TimeSpan.Zero),
                EscalatedAt = null,
                CreatedAt = new DateTimeOffset(2026, 12, 22, 18, 0, 0, TimeSpan.Zero),
                UpdatedAt = new DateTimeOffset(2026, 12, 22, 18, 0, 0, TimeSpan.Zero)
            },
            new ComplaintTicket
            {
                Id = Guid.Parse("5efbb9c8-ae09-4795-976d-d9da3c01fa12"),
                TicketNumber = "CMP-20261224-0002",
                CustomerId = Guid.Parse("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"),
                Category = "Account access",
                Subject = "Unable to access online banking",
                Description = "Customer is unable to sign in after a password reset and needs assistance.",
                Priority = ComplaintPriority.High,
                Status = ComplaintStatus.InProgress,
                AssignedTo = "Support Team B",
                SlaDueAt = new DateTimeOffset(2026, 12, 24, 18, 0, 0, TimeSpan.Zero),
                EscalatedAt = null,
                CreatedAt = new DateTimeOffset(2026, 12, 23, 18, 0, 0, TimeSpan.Zero),
                UpdatedAt = new DateTimeOffset(2026, 12, 24, 8, 0, 0, TimeSpan.Zero)
            });
    }
}
