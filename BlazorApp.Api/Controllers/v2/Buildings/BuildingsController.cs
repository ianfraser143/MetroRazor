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
    public class BuildingsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public BuildingsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/buildings
        [HttpGet]
        public async Task<ActionResult<List<Buildings>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllBuildingsQuery());
            return Ok(result);
        }

        // GET: api/v2/buildings/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<Buildings>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetBuildingsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/buildings
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Buildings item)
        {
            await _bus.SendAsync(new CreateBuildingsCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/buildings/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Buildings item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateBuildingsCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/buildings/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteBuildingsCommand(id));
            return NoContent();
        }
    }
}
