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
    public class FloorsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public FloorsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/floors
        [HttpGet]
        public async Task<ActionResult<List<Floors>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllFloorsQuery());
            return Ok(result);
        }

        // GET: api/v2/floors/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<Floors>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetFloorsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/floors
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Floors item)
        {
            await _bus.SendAsync(new CreateFloorsCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/floors/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Floors item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateFloorsCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/floors/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteFloorsCommand(id));
            return NoContent();
        }
    }
}
