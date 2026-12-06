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
    public class AgenciesResourcesController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public AgenciesResourcesController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/agenciesresources
        [HttpGet]
        public async Task<ActionResult<List<AgenciesResources>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllAgenciesResourcesQuery());
            return Ok(result);
        }

        // GET: api/v2/agenciesresources/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<AgenciesResources>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetAgenciesResourcesByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/agenciesresources
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] AgenciesResources item)
        {
            await _bus.SendAsync(new CreateAgenciesResourcesCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }



        // PUT: api/v2/agenciesresources/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] AgenciesResources item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateAgenciesResourcesCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/agenciesresources/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteAgenciesResourcesCommand(id));
            return NoContent();
        }
    }
}
