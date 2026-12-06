using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Event
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public EventsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/events
        [HttpGet]
        public async Task<ActionResult<List<Events>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllEventsQuery());
            return Ok(result);
        }

        // GET: api/v1/events/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Events>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetEventsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/events
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Events events)
        {
            await _bus.SendAsync(new CreateEventsCommand(events));
            return CreatedAtAction(nameof(GetById), new { id = events._id }, null);
        }

        // PUT: api/v1/events/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Events events)
        {
            if (id != events._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateEventsCommand(events));
            return NoContent();
        }

        // DELETE: api/v1/events/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteEventsCommand(id));
            return NoContent();
        }
    }
}


