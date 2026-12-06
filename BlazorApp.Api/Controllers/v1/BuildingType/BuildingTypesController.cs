using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.BuildingType
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BuildingTypesController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public BuildingTypesController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/buildingtypes
        [HttpGet]
        public async Task<ActionResult<List<BuildingTypes>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllBuildingTypesQuery());
            return Ok(result);
        }

        // GET: api/v1/buildingtypes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingTypes>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetBuildingTypesByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/buildingtypes
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] BuildingTypes buildingtypes)
        {
            await _bus.SendAsync(new CreateBuildingTypesCommand(buildingtypes));
            return CreatedAtAction(nameof(GetById), new { id = buildingtypes._id }, null);
        }

        // PUT: api/v1/buildingtypes/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] BuildingTypes buildingtypes)
        {
            if (id != buildingtypes._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateBuildingTypesCommand(buildingtypes));
            return NoContent();
        }

        // DELETE: api/v1/buildingtypes/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteBuildingTypesCommand(id));
            return NoContent();
        }
    }
}


