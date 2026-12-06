using Asp.Versioning;
using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v2
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AgenciesController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public AgenciesController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/agencies
        [HttpGet]
        public async Task<ActionResult<List<Agencies>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllAgenciesQuery());
            return Ok(result);
        }

        // GET: api/v2/agencies/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<Agencies>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetAgenciesByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/agencies
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Agencies item)
        {
            await _bus.SendAsync(new CreateAgenciesCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/agencies/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Agencies item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateAgenciesCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/agencies/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteAgenciesCommand(id));
            return NoContent();
        }
    }
}
