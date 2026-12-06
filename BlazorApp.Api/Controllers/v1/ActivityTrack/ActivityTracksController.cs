using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.ActivityTrack
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ActivityTracksController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public ActivityTracksController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/activityTracks
        [HttpGet]
        public async Task<ActionResult<List<ActivityTracks>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllActivityTracksQuery());
            return Ok(result);
        }

        // GET: api/v1/activityTracks/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ActivityTracks>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetActivityTracksByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/activityTracks
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ActivityTracks activityTracks)
        {
            await _bus.SendAsync(new CreateActivityTracksCommand(activityTracks));
            return CreatedAtAction(nameof(GetById), new { id = activityTracks._id }, null);
        }

        // PUT: api/v1/activityTracks/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] ActivityTracks activityTracks)
        {
            if (id != activityTracks._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateActivityTracksCommand(activityTracks));
            return NoContent();
        }

        // DELETE: api/v1/activityTracks/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteActivityTracksCommand(id));
            return NoContent();
        }
    }
}


