using System.ComponentModel.DataAnnotations;
using CustomerProfile.Api.Data;
using CustomerProfile.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomerProfile.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/customers")]
public class CustomersController(CustomerDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Customer>>> GetAll(
        [FromQuery] string? q,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var customers = dbContext.Customers.AsNoTracking();
        var filter = string.IsNullOrWhiteSpace(q) ? search : q;
        if (!string.IsNullOrWhiteSpace(filter))
        {
            customers = customers.Where(customer =>
                customer.FullName.Contains(filter)
                || customer.Email.Contains(filter)
                || customer.Phone.Contains(filter));
        }

        return Ok(await customers.OrderBy(customer => customer.FullName)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Customer>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers.AsNoTracking()
            .FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Create(
        [FromBody] CustomerRequest request,
        CancellationToken cancellationToken)
    {
        if (await dbContext.Customers.AnyAsync(customer => customer.Email == request.Email, cancellationToken))
        {
            return Conflict(new { message = "A customer with this email already exists." });
        }

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            KycStatus = request.KycStatus,
            Segment = request.Segment,
            RelationshipHealthScore = request.RelationshipHealthScore,
            CreatedAt = DateTimeOffset.UtcNow
        };

        dbContext.Customers.Add(customer);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] CustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers.FindAsync([id], cancellationToken);
        if (customer is null)
        {
            return NotFound();
        }

        if (await dbContext.Customers.AnyAsync(
                existing => existing.Id != id && existing.Email == request.Email,
                cancellationToken))
        {
            return Conflict(new { message = "A customer with this email already exists." });
        }

        customer.FullName = request.FullName;
        customer.Email = request.Email;
        customer.Phone = request.Phone;
        customer.KycStatus = request.KycStatus;
        customer.Segment = request.Segment;
        customer.RelationshipHealthScore = request.RelationshipHealthScore;
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

public sealed class CustomerRequest
{
    [Required, MaxLength(200)]
    public required string FullName { get; init; }

    [Required, EmailAddress, MaxLength(320)]
    public required string Email { get; init; }

    [Required, MaxLength(50)]
    public required string Phone { get; init; }

    [Required, MaxLength(50)]
    public required string KycStatus { get; init; }

    [Required, MaxLength(50)]
    public required string Segment { get; init; }

    [Range(0, 100)]
    public int RelationshipHealthScore { get; init; }
}
