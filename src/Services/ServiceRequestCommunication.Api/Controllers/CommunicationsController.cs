using ServiceRequestCommunication.Api.Data;
using ServiceRequestCommunication.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ServiceRequestCommunication.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/communications")]
public class CommunicationsController(ServiceRequestDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CommunicationLog>>> GetCommunications(
        [FromQuery] Guid? customerId,
        [FromQuery] CommunicationChannel? channel,
        CancellationToken cancellationToken)
    {
        var communications = dbContext.CommunicationLogs.AsNoTracking();
        if (customerId.HasValue)
        {
            communications = communications.Where(log => log.CustomerId == customerId.Value);
        }

        if (channel.HasValue)
        {
            communications = communications.Where(log => log.Channel == channel.Value);
        }

        return Ok(await communications.OrderByDescending(log => log.OccurredAt)
            .ToListAsync(cancellationToken));
    }
}
