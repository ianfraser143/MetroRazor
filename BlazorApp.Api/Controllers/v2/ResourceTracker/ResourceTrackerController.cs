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
    public class ResourceTrackerController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public ResourceTrackerController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/resourcetracker
        [HttpGet]
        public async Task<ActionResult<List<ResourceTracker>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllResourceTrackerQuery());
            return Ok(result);
        }

        // GET: api/v2/resourcetracker/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<ResourceTracker>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetResourceTrackerByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/resourcetracker
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ResourceTracker item)
        {
            await _bus.SendAsync(new CreateResourceTrackerCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/resourcetracker/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] ResourceTracker item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateResourceTrackerCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/resourcetracker/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteResourceTrackerCommand(id));
            return NoContent();
        }
    }
}
