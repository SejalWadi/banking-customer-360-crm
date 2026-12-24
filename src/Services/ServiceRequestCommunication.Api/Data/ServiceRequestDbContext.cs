using Microsoft.EntityFrameworkCore;
using ServiceRequestCommunication.Api.Models;

namespace ServiceRequestCommunication.Api.Data;

public class ServiceRequestDbContext(DbContextOptions<ServiceRequestDbContext> options) : DbContext(options)
{
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    public DbSet<CommunicationLog> CommunicationLogs => Set<CommunicationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var requests = modelBuilder.Entity<ServiceRequest>();
        requests.HasIndex(request => request.RequestNumber).IsUnique();
        requests.HasMany(request => request.CommunicationLogs)
            .WithOne(log => log.ServiceRequest)
            .HasForeignKey(log => log.ReferenceId)
            .OnDelete(DeleteBehavior.SetNull);
        requests.HasData(
            new ServiceRequest
            {
                Id = Guid.Parse("c5bd7606-bf97-4b79-99d5-3eb2480af14f"),
                RequestNumber = "SR-20250115-0001",
                CustomerId = Guid.Parse("d785ce2a-e680-43bb-8434-539c2235f120"),
                AccountId = Guid.Parse("e61edb6e-d1bb-42a8-9777-744b25bc5f32"),
                RequestType = ServiceRequestType.ChequeBook,
                Status = ServiceRequestStatus.PendingApproval,
                RequestedBy = "demo",
                ApprovedBy = null,
                ApprovalNotes = null,
                CreatedAt = new DateTimeOffset(2025, 1, 15, 9, 0, 0, TimeSpan.Zero),
                UpdatedAt = new DateTimeOffset(2025, 1, 15, 9, 0, 0, TimeSpan.Zero)
            },
            new ServiceRequest
            {
                Id = Guid.Parse("2ce1116b-c1f0-4dd2-a9a8-40e9269787dd"),
                RequestNumber = "SR-20250202-0002",
                CustomerId = Guid.Parse("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"),
                AccountId = Guid.Parse("2aa9a276-e8c9-4649-b62d-af90ed931f63"),
                RequestType = ServiceRequestType.LimitChange,
                Status = ServiceRequestStatus.Approved,
                RequestedBy = "customer-agent-1",
                ApprovedBy = "supervisor-1",
                ApprovalNotes = "Verified supporting information.",
                CreatedAt = new DateTimeOffset(2025, 2, 2, 10, 0, 0, TimeSpan.Zero),
                UpdatedAt = new DateTimeOffset(2025, 2, 2, 13, 30, 0, TimeSpan.Zero)
            });

        var logs = modelBuilder.Entity<CommunicationLog>();
        logs.HasIndex(log => log.ReferenceId);
        logs.HasData(
            new CommunicationLog
            {
                Id = Guid.Parse("99b22cf4-8e61-4545-99d9-ea9231d2f41e"),
                CustomerId = Guid.Parse("d785ce2a-e680-43bb-8434-539c2235f120"),
                Channel = CommunicationChannel.Email,
                Direction = CommunicationDirection.Inbound,
                Subject = "Cheque book request",
                Summary = "Customer requested a cheque book through online banking.",
                ReferenceId = Guid.Parse("c5bd7606-bf97-4b79-99d5-3eb2480af14f"),
                OccurredAt = new DateTimeOffset(2025, 1, 15, 8, 55, 0, TimeSpan.Zero)
            },
            new CommunicationLog
            {
                Id = Guid.Parse("e11c640d-6112-4c14-a5ba-39020acfc14c"),
                CustomerId = Guid.Parse("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"),
                Channel = CommunicationChannel.Call,
                Direction = CommunicationDirection.Inbound,
                Subject = "Limit increase follow-up",
                Summary = "Customer called to request a limit increase on the current account.",
                ReferenceId = Guid.Parse("2ce1116b-c1f0-4dd2-a9a8-40e9269787dd"),
                OccurredAt = new DateTimeOffset(2025, 2, 2, 9, 45, 0, TimeSpan.Zero)
            },
            new CommunicationLog
            {
                Id = Guid.Parse("59a79d91-e632-45af-b2e1-5352f412138d"),
                CustomerId = Guid.Parse("d785ce2a-e680-43bb-8434-539c2235f120"),
                Channel = CommunicationChannel.SMS,
                Direction = CommunicationDirection.Outbound,
                Subject = "Service request received",
                Summary = "We received your cheque book request and it is pending approval.",
                ReferenceId = Guid.Parse("c5bd7606-bf97-4b79-99d5-3eb2480af14f"),
                OccurredAt = new DateTimeOffset(2025, 1, 15, 9, 1, 0, TimeSpan.Zero)
            });
    }
}
