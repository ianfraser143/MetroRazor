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
    public class IncidentsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public IncidentsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/incidents
        [HttpGet]
        public async Task<ActionResult<List<Incidents>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllIncidentsQuery());
            return Ok(result);
        }

        // GET: api/v2/incidents/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<Incidents>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetIncidentsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/incidents
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Incidents item)
        {
            await _bus.SendAsync(new CreateIncidentsCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/incidents/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Incidents item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateIncidentsCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/incidents/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteIncidentsCommand(id));
            return NoContent();
        }
    }
}
