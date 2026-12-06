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
    public class ActivitesController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public ActivitesController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/activites
        [HttpGet]
        public async Task<ActionResult<List<Activites>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllActivitesQuery());
            return Ok(result);
        }

        // GET: api/v2/activites/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<Activites>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetActivitesByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/activites
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Activites item)
        {
            await _bus.SendAsync(new CreateActivitesCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/activites/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Activites item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateActivitesCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/activites/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteActivitesCommand(id));
            return NoContent();
        }
    }
}
