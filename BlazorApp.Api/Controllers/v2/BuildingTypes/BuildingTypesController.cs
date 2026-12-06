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
    public class BuildingTypesController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public BuildingTypesController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/buildingtypes
        [HttpGet]
        public async Task<ActionResult<List<BuildingTypes>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllBuildingTypesQuery());
            return Ok(result);
        }

        // GET: api/v2/buildingtypes/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingTypes>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetBuildingTypesByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/buildingtypes
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] BuildingTypes item)
        {
            await _bus.SendAsync(new CreateBuildingTypesCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/buildingtypes/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] BuildingTypes item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateBuildingTypesCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/buildingtypes/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteBuildingTypesCommand(id));
            return NoContent();
        }
    }
}
