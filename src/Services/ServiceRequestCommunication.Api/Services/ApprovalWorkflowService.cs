using System.Data;
using ServiceRequestCommunication.Api.Data;
using ServiceRequestCommunication.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ServiceRequestCommunication.Api.Services;

public sealed class ApprovalWorkflowException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public class ApprovalWorkflowService(ServiceRequestDbContext dbContext, TimeProvider timeProvider)
{
    public Task<ServiceRequest> ApproveAsync(
        Guid requestId,
        string approver,
        string? notes,
        CancellationToken cancellationToken) =>
        DecideAsync(requestId, approver, notes, ServiceRequestStatus.Approved, cancellationToken);

    public Task<ServiceRequest> RejectAsync(
        Guid requestId,
        string approver,
        string? notes,
        CancellationToken cancellationToken) =>
        DecideAsync(requestId, approver, notes, ServiceRequestStatus.Rejected, cancellationToken);

    private async Task<ServiceRequest> DecideAsync(
        Guid requestId,
        string approver,
        string? notes,
        ServiceRequestStatus decision,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var request = await dbContext.ServiceRequests.FirstOrDefaultAsync(
            item => item.Id == requestId, cancellationToken)
            ?? throw new ApprovalWorkflowException(StatusCodes.Status404NotFound, "Service request was not found.");

        if (request.Status != ServiceRequestStatus.PendingApproval)
        {
            throw new ApprovalWorkflowException(StatusCodes.Status409Conflict,
                "Only pending service requests can be approved or rejected.");
        }

        if (string.Equals(request.RequestedBy, approver, StringComparison.OrdinalIgnoreCase))
        {
            throw new ApprovalWorkflowException(StatusCodes.Status403Forbidden,
                "The requester cannot approve or reject their own service request.");
        }

        var now = timeProvider.GetUtcNow();
        request.Status = decision;
        request.ApprovedBy = approver;
        request.ApprovalNotes = notes;
        request.UpdatedAt = now;
        dbContext.CommunicationLogs.Add(new CommunicationLog
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            Channel = CommunicationChannel.InAppPortal,
            Direction = CommunicationDirection.Outbound,
            Subject = $"Service request {decision.ToString().ToLowerInvariant()}",
            Summary = string.IsNullOrWhiteSpace(notes)
                ? $"Request {request.RequestNumber} was {decision.ToString().ToLowerInvariant()} by {approver}."
                : $"Request {request.RequestNumber} was {decision.ToString().ToLowerInvariant()} by {approver}. Notes: {notes}",
            ReferenceId = request.Id,
            ServiceRequest = request,
            OccurredAt = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return request;
    }
}
