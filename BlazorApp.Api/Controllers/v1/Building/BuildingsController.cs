using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Building
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BuildingsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public BuildingsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/buildings
        [HttpGet]
        public async Task<ActionResult<List<Buildings>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllBuildingsQuery());
            return Ok(result);
        }

        // GET: api/v1/buildings/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Buildings>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetBuildingsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/buildings
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Buildings buildings)
        {
            await _bus.SendAsync(new CreateBuildingsCommand(buildings));
            return CreatedAtAction(nameof(GetById), new { id = buildings._id }, null);
        }

        // PUT: api/v1/buildings/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Buildings buildings)
        {
            if (id != buildings._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateBuildingsCommand(buildings));
            return NoContent();
        }

        // DELETE: api/v1/buildings/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteBuildingsCommand(id));
            return NoContent();
        }
    }
}


