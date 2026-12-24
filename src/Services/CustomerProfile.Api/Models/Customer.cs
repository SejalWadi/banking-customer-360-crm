using System.ComponentModel.DataAnnotations;

namespace CustomerProfile.Api.Models;

public class Customer
{
    public Guid Id { get; set; }

    [Required, MaxLength(200)]
    public required string FullName { get; set; }

    [Required, EmailAddress, MaxLength(320)]
    public required string Email { get; set; }

    [Required, MaxLength(50)]
    public required string Phone { get; set; }

    [Required, MaxLength(50)]
    public required string KycStatus { get; set; }

    [Required, MaxLength(50)]
    public required string Segment { get; set; }

    [Range(0, 100)]
    public int RelationshipHealthScore { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
