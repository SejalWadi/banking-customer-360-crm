using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ComplaintManagement.Api.Data;
using ComplaintManagement.Api.Models;
using ComplaintManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/complaints")]
public class ComplaintsController(
    ComplaintDbContext dbContext,
    SlaService slaService,
    TimeProvider timeProvider) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ComplaintTicket>>> GetComplaints(
        [FromQuery] Guid? customerId,
        [FromQuery] ComplaintStatus? status,
        [FromQuery] bool overdueOnly = false,
        CancellationToken cancellationToken = default)
    {
        var complaints = dbContext.Complaints.AsNoTracking();
        if (customerId.HasValue)
        {
            complaints = complaints.Where(complaint => complaint.CustomerId == customerId.Value);
        }

        if (status.HasValue)
        {
            complaints = complaints.Where(complaint => complaint.Status == status.Value);
        }

        if (overdueOnly)
        {
            var now = timeProvider.GetUtcNow();
            complaints = complaints.Where(complaint =>
                complaint.Status != ComplaintStatus.Resolved
                && complaint.Status != ComplaintStatus.Closed
                && complaint.SlaDueAt <= now);
        }

        return Ok(await complaints.OrderBy(complaint => complaint.SlaDueAt)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ComplaintTicket>> GetComplaint(Guid id, CancellationToken cancellationToken)
    {
        var complaint = await dbContext.Complaints.AsNoTracking()
            .FirstOrDefaultAsync(complaint => complaint.Id == id, cancellationToken);
        return complaint is null ? NotFound() : Ok(complaint);
    }

    [HttpPost]
    public async Task<ActionResult<ComplaintTicket>> CreateComplaint(
        [FromBody] CreateComplaintRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.Priority))
        {
            return BadRequest(new { message = "The complaint priority is invalid." });
        }

        var now = timeProvider.GetUtcNow();
        string ticketNumber;
        do
        {
            ticketNumber = $"CMP-{now:yyyyMMdd}-{Guid.NewGuid():N}"[..22];
        }
        while (await dbContext.Complaints.AnyAsync(
                   complaint => complaint.TicketNumber == ticketNumber,
                   cancellationToken));

        var complaint = new ComplaintTicket
        {
            Id = Guid.NewGuid(),
            TicketNumber = ticketNumber,
            CustomerId = request.CustomerId,
            Category = request.Category,
            Subject = request.Subject,
            Description = request.Description,
            Priority = request.Priority,
            Status = ComplaintStatus.Open,
            AssignedTo = request.AssignedTo,
            SlaDueAt = slaService.CalculateDeadline(request.Priority, now),
            CreatedAt = now,
            UpdatedAt = now
        };
        var changedBy = GetChangedBy();
        dbContext.Complaints.Add(complaint);
        dbContext.AuditLogs.Add(new ComplaintAuditLog
        {
            Id = Guid.NewGuid(),
            ComplaintId = complaint.Id,
            Complaint = complaint,
            Action = "Complaint created.",
            Notes = null,
            ChangedBy = changedBy,
            ChangedAt = now
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetComplaint), new { id = complaint.Id }, complaint);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ComplaintTicket>> ChangeStatus(
        Guid id,
        [FromBody] ChangeComplaintStatusRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var complaint = await slaService.ChangeStatusAsync(
                id, request.Status, GetChangedBy(), request.Notes, cancellationToken);
            return Ok(complaint);
        }
        catch (ComplaintTransitionException exception)
        {
            return StatusCode(exception.StatusCode, new { message = exception.Message });
        }
    }

    [HttpPost("{id:guid}/escalate")]
    public async Task<ActionResult<ComplaintTicket>> Escalate(
        Guid id,
        [FromQuery] string? notes,
        CancellationToken cancellationToken)
    {
        try
        {
            var complaint = await slaService.EscalateAsync(
                id, GetChangedBy(), notes, cancellationToken);
            return Ok(complaint);
        }
        catch (ComplaintTransitionException exception)
        {
            return StatusCode(exception.StatusCode, new { message = exception.Message });
        }
    }

    private string GetChangedBy() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? User.Identity?.Name
        ?? "authenticated-user";
}

public sealed class CreateComplaintRequest
{
    public required Guid CustomerId { get; init; }

    [Required, MaxLength(100)]
    public required string Category { get; init; }

    [Required, MaxLength(200)]
    public required string Subject { get; init; }

    [Required, MaxLength(4000)]
    public required string Description { get; init; }

    public required ComplaintPriority Priority { get; init; }

    [MaxLength(200)]
    public string? AssignedTo { get; init; }
}

public sealed class ChangeComplaintStatusRequest
{
    public required ComplaintStatus Status { get; init; }

    [MaxLength(2000)]
    public string? Notes { get; init; }
}
