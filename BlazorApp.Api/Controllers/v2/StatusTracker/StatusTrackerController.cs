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
    public class StatusTrackerController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public StatusTrackerController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/statustracker
        [HttpGet]
        public async Task<ActionResult<List<StatusTracker>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllStatusTrackerQuery());
            return Ok(result);
        }

        // GET: api/v2/statustracker/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<StatusTracker>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetStatusTrackerByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/statustracker
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] StatusTracker item)
        {
            await _bus.SendAsync(new CreateStatusTrackerCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/statustracker/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] StatusTracker item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateStatusTrackerCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/statustracker/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteStatusTrackerCommand(id));
            return NoContent();
        }
    }
}
