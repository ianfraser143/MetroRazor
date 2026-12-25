using Asp.Versioning;
using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class TenantsController : ControllerBase
{
    private readonly ILiteBus _bus;
    public TenantsController(ILiteBus bus) => _bus = bus;

    [HttpGet]
    public async Task<ActionResult<List<Tenants>>> GetAll() => Ok(await _bus.QueryAsync(new GetAllTenantsQuery()));

    [HttpGet("{id}")]
    public async Task<ActionResult<Tenants>> GetById(string id)
    {
        var result = await _bus.QueryAsync(new GetTenantsByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Tenants item)
    {
        await _bus.SendAsync(new CreateTenantsCommand(item));
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, [FromBody] Tenants item)
    {
        if (id != item.Id) return BadRequest("Id mismatch");
        await _bus.SendAsync(new UpdateTenantsCommand(item));
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        await _bus.SendAsync(new DeleteTenantsCommand(id));
        return NoContent();
    }
}
