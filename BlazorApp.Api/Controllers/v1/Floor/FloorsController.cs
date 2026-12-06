using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Floor
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class FloorsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public FloorsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/floors
        [HttpGet]
        public async Task<ActionResult<List<Floors>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllFloorsQuery());
            return Ok(result);
        }

        // GET: api/v1/floors/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Floors>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetFloorsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/floors
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Floors floors)
        {
            await _bus.SendAsync(new CreateFloorsCommand(floors));
            return CreatedAtAction(nameof(GetById), new { id = floors._id }, null);
        }

        // PUT: api/v1/floors/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Floors floors)
        {
            if (id != floors._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateFloorsCommand(floors));
            return NoContent();
        }

        // DELETE: api/v1/floors/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteFloorsCommand(id));
            return NoContent();
        }
    }
}


