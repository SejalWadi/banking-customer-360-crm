using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ServiceRequestCommunication.Api.Models;

public enum CommunicationChannel
{
    Email,
    SMS,
    Call,
    InAppPortal
}

public enum CommunicationDirection
{
    Inbound,
    Outbound
}

public class CommunicationLog
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public CommunicationChannel Channel { get; set; }

    public CommunicationDirection Direction { get; set; }

    [Required, MaxLength(200)]
    public required string Subject { get; set; }

    [Required, MaxLength(4000)]
    public required string Summary { get; set; }

    public Guid? ReferenceId { get; set; }

    [JsonIgnore]
    public ServiceRequest? ServiceRequest { get; set; }

    public DateTimeOffset OccurredAt { get; set; }
}
