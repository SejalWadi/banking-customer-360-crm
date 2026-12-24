using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ComplaintManagement.Api.Models;

public enum ComplaintPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum ComplaintStatus
{
    Open,
    InProgress,
    Escalated,
    Resolved,
    Closed
}

public class ComplaintTicket
{
    public Guid Id { get; set; }

    [Required, MaxLength(40)]
    public required string TicketNumber { get; set; }

    public Guid CustomerId { get; set; }

    [Required, MaxLength(100)]
    public required string Category { get; set; }

    [Required, MaxLength(200)]
    public required string Subject { get; set; }

    [Required, MaxLength(4000)]
    public required string Description { get; set; }

    public ComplaintPriority Priority { get; set; }

    public ComplaintStatus Status { get; set; }

    [MaxLength(200)]
    public string? AssignedTo { get; set; }

    public DateTimeOffset SlaDueAt { get; set; }

    public DateTimeOffset? EscalatedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    [JsonIgnore]
    public ICollection<ComplaintAuditLog> AuditLogs { get; } = new List<ComplaintAuditLog>();
}
