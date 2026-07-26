using Inovar_Assessment.Dtos;
using Inovar_Assessment.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inovar_Assessment.Controllers;

[ApiController]
[Route("opportunities")]
[Produces("application/json")]
public class OpportunitiesController(IOpportunityService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<OpportunityResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<OpportunityResponse>>> List(
        [FromQuery] OpportunityQueryParameters query, CancellationToken ct)
    {
        var result = await service.ListAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<OpportunityResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OpportunityResponse>> GetById(int id, CancellationToken ct)
    {
        var result = await service.GetByIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [ProducesResponseType<OpportunityResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OpportunityResponse>> Create(
        [FromBody] CreateOpportunityRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}/publish")]
    [ProducesResponseType<OpportunityResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OpportunityResponse>> Publish(int id, CancellationToken ct)
    {
        var result = await service.PublishAsync(id, ct);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
