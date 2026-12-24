using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceRequestCommunication.Api.Data;
using ServiceRequestCommunication.Api.Models;
using ServiceRequestCommunication.Api.Services;

namespace ServiceRequestCommunication.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/service-requests")]
public class ServiceRequestsController(
    ServiceRequestDbContext dbContext,
    ApprovalWorkflowService approvalWorkflow,
    TimeProvider timeProvider) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceRequest>>> GetServiceRequests(
        [FromQuery] Guid? customerId,
        [FromQuery] ServiceRequestStatus? status,
        CancellationToken cancellationToken)
    {
        var requests = dbContext.ServiceRequests.AsNoTracking();
        if (customerId.HasValue)
        {
            requests = requests.Where(request => request.CustomerId == customerId.Value);
        }

        if (status.HasValue)
        {
            requests = requests.Where(request => request.Status == status.Value);
        }

        return Ok(await requests.OrderByDescending(request => request.CreatedAt)
            .ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ServiceRequest>> CreateServiceRequest(
        [FromBody] CreateServiceRequestRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.RequestType))
        {
            return BadRequest(new { message = "The service request type is invalid." });
        }

        var requestedBy = GetAuthenticatedActor();
        if (requestedBy is null)
        {
            return Unauthorized();
        }

        var now = timeProvider.GetUtcNow();
        string requestNumber;
        do
        {
            requestNumber = $"SR-{now:yyyyMMdd}-{Guid.NewGuid():N}"[..22];
        }
        while (await dbContext.ServiceRequests.AnyAsync(
                   existing => existing.RequestNumber == requestNumber,
                   cancellationToken));

        var serviceRequest = new ServiceRequest
        {
            Id = Guid.NewGuid(),
            RequestNumber = requestNumber,
            CustomerId = request.CustomerId,
            AccountId = request.AccountId,
            RequestType = request.RequestType,
            Status = ServiceRequestStatus.PendingApproval,
            RequestedBy = requestedBy,
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.ServiceRequests.Add(serviceRequest);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetServiceRequests), new { customerId = serviceRequest.CustomerId }, serviceRequest);
    }

    [HttpPost("{id:guid}/approve")]
    public Task<ActionResult<ServiceRequest>> Approve(
        Guid id,
        [FromBody] DecisionRequest? request,
        CancellationToken cancellationToken) =>
        DecideAsync(id, request?.Notes, approve: true, cancellationToken);

    [HttpPost("{id:guid}/reject")]
    public Task<ActionResult<ServiceRequest>> Reject(
        Guid id,
        [FromBody] DecisionRequest? request,
        CancellationToken cancellationToken) =>
        DecideAsync(id, request?.Notes, approve: false, cancellationToken);

    private async Task<ActionResult<ServiceRequest>> DecideAsync(
        Guid id,
        string? notes,
        bool approve,
        CancellationToken cancellationToken)
    {
        var actor = GetAuthenticatedActor();
        if (actor is null)
        {
            return Unauthorized();
        }

        try
        {
            var request = approve
                ? await approvalWorkflow.ApproveAsync(id, actor, notes, cancellationToken)
                : await approvalWorkflow.RejectAsync(id, actor, notes, cancellationToken);
            return Ok(request);
        }
        catch (ApprovalWorkflowException exception)
        {
            return StatusCode(exception.StatusCode, new { message = exception.Message });
        }
    }

    private string? GetAuthenticatedActor() =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? User.FindFirst("sub")?.Value
        ?? User.Identity?.Name;
}

public sealed class CreateServiceRequestRequest
{
    public required Guid CustomerId { get; init; }

    public Guid? AccountId { get; init; }

    public required ServiceRequestType RequestType { get; init; }
}

public sealed class DecisionRequest
{
    [MaxLength(2000)]
    public string? Notes { get; init; }
}
