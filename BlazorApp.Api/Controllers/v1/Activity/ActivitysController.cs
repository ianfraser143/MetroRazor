using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Activity
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivitysController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public ActivitysController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/activitys
        [HttpGet]
        public async Task<ActionResult<List<Activitys>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllActivitysQuery());
            return Ok(result);
        }

        // GET: api/activitys/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Activitys>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetActivitysByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/activitys
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Activitys activitys)
        {
            await _bus.SendAsync(new CreateActivitysCommand(activitys));
            return CreatedAtAction(nameof(GetById), new { id = activitys._id }, null);
        }

        // PUT: api/activitys/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Activitys activitys)
        {
            if (id != activitys._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateActivitysCommand(activitys));
            return NoContent();
        }

        // DELETE: api/activitys/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteActivitysCommand(id));
            return NoContent();
        }
    }
}


