using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ComplaintManagement.Api.Models;

public class ComplaintAuditLog
{
    public Guid Id { get; set; }

    public Guid ComplaintId { get; set; }

    [JsonIgnore]
    public required ComplaintTicket Complaint { get; set; }

    [Required, MaxLength(100)]
    public required string Action { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    [Required, MaxLength(200)]
    public required string ChangedBy { get; set; }

    public DateTimeOffset ChangedAt { get; set; }
}
