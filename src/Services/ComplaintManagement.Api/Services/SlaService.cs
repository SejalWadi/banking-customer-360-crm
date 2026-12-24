using ComplaintManagement.Api.Data;
using ComplaintManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ComplaintManagement.Api.Services;

public sealed class ComplaintTransitionException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public class SlaService(ComplaintDbContext dbContext, TimeProvider timeProvider)
{
    public DateTimeOffset CalculateDeadline(ComplaintPriority priority, DateTimeOffset createdAt) =>
        createdAt + priority switch
        {
            ComplaintPriority.Critical => TimeSpan.FromHours(4),
            ComplaintPriority.High => TimeSpan.FromHours(24),
            ComplaintPriority.Medium => TimeSpan.FromHours(72),
            ComplaintPriority.Low => TimeSpan.FromHours(120),
            _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, "Unknown complaint priority.")
        };

    public bool IsOverdue(ComplaintTicket complaint, DateTimeOffset? asOf = null) =>
        complaint.Status is not ComplaintStatus.Resolved and not ComplaintStatus.Closed
        && complaint.SlaDueAt <= (asOf ?? timeProvider.GetUtcNow());

    public async Task<ComplaintTicket> ChangeStatusAsync(
        Guid complaintId,
        ComplaintStatus status,
        string changedBy,
        string? notes,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ComplaintTransitionException(StatusCodes.Status400BadRequest, "The complaint status is invalid.");
        }

        var complaint = await FindOpenTicketAsync(complaintId, cancellationToken);
        var current = complaint.Status;
        if (current == status)
        {
            throw new ComplaintTransitionException(StatusCodes.Status409Conflict,
                "The complaint already has the requested status.");
        }

        var allowed = current switch
        {
            ComplaintStatus.Open => status is ComplaintStatus.InProgress or ComplaintStatus.Escalated
                or ComplaintStatus.Resolved or ComplaintStatus.Closed,
            ComplaintStatus.InProgress => status is ComplaintStatus.Escalated or ComplaintStatus.Resolved
                or ComplaintStatus.Closed,
            ComplaintStatus.Escalated => status is ComplaintStatus.InProgress or ComplaintStatus.Resolved
                or ComplaintStatus.Closed,
            ComplaintStatus.Resolved => status == ComplaintStatus.Closed,
            ComplaintStatus.Closed => false,
            _ => false
        };
        if (!allowed)
        {
            throw new ComplaintTransitionException( StatusCodes.Status409Conflict,
                $"Transition from {current} to {status} is not allowed.");
        }

        var now = timeProvider.GetUtcNow();
        complaint.Status = status;
        complaint.UpdatedAt = now;
        if (status == ComplaintStatus.Escalated)
        {
            complaint.EscalatedAt ??= now;
        }

        dbContext.AuditLogs.Add(CreateAuditLog(complaint, $"Status changed from {current} to {status}.",
            notes, changedBy, now));
        await dbContext.SaveChangesAsync(cancellationToken);
        return complaint;
    }

    public async Task<ComplaintTicket> EscalateAsync(
        Guid complaintId,
        string changedBy,
        string? notes,
        CancellationToken cancellationToken)
    {
        var complaint = await FindOpenTicketAsync(complaintId, cancellationToken);
        if (complaint.Status == ComplaintStatus.Escalated)
        {
            throw new ComplaintTransitionException(StatusCodes.Status409Conflict,
                "The complaint is already escalated.");
        }

        if (complaint.Status is ComplaintStatus.Resolved or ComplaintStatus.Closed)
        {
            throw new ComplaintTransitionException(StatusCodes.Status409Conflict,
                "Resolved or closed complaints cannot be escalated.");
        }

        var previousStatus = complaint.Status;
        var now = timeProvider.GetUtcNow();
        complaint.Status = ComplaintStatus.Escalated;
        complaint.EscalatedAt = now;
        complaint.UpdatedAt = now;
        dbContext.AuditLogs.Add(CreateAuditLog(complaint, $"Complaint escalated from {previousStatus}.",
            notes, changedBy, now));
        await dbContext.SaveChangesAsync(cancellationToken);
        return complaint;
    }

    private async Task<ComplaintTicket> FindOpenTicketAsync(Guid complaintId, CancellationToken cancellationToken) =>
        await dbContext.Complaints.FirstOrDefaultAsync(complaint => complaint.Id == complaintId, cancellationToken)
        ?? throw new ComplaintTransitionException(StatusCodes.Status404NotFound, "Complaint was not found.");

    private static ComplaintAuditLog CreateAuditLog(
        ComplaintTicket complaint,
        string action,
        string? notes,
        string changedBy,
        DateTimeOffset changedAt) => new()
    {
        Id = Guid.NewGuid(),
        ComplaintId = complaint.Id,
        Complaint = complaint,
        Action = action,
        Notes = notes,
        ChangedBy = changedBy,
        ChangedAt = changedAt
    };
}
