using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ServiceRequestCommunication.Api.Models;

public enum ServiceRequestType
{
    ChequeBook,
    DebitCard,
    AddressUpdate,
    CardBlock,
    LimitChange
}

public enum ServiceRequestStatus
{
    PendingApproval,
    Approved,
    Rejected,
    Completed
}

public class ServiceRequest
{
    public Guid Id { get; set; }

    [Required, MaxLength(40)]
    public required string RequestNumber { get; set; }

    public Guid CustomerId { get; set; }

    public Guid? AccountId { get; set; }

    public ServiceRequestType RequestType { get; set; }

    public ServiceRequestStatus Status { get; set; }

    [Required, MaxLength(200)]
    public required string RequestedBy { get; set; }

    [MaxLength(200)]
    public string? ApprovedBy { get; set; }

    [MaxLength(2000)]
    public string? ApprovalNotes { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    [JsonIgnore]
    public ICollection<CommunicationLog> CommunicationLogs { get; } = new List<CommunicationLog>();
}
