using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.StatusOption
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class StatusOptionsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public StatusOptionsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/statusoptions   
        [HttpGet]
        public async Task<ActionResult<List<StatusOptions>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllStatusOptionsQuery());
            return Ok(result);
        }

        // GET: api/v1/statusoptions/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<StatusOptions>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetStatusOptionsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/statusoptions
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] StatusOptions statusOptions)
        {
            await _bus.SendAsync(new CreateStatusOptionsCommand(statusOptions));
            return CreatedAtAction(nameof(GetById), new { id = statusOptions._id }, null);
        }

        // PUT: api/v1/statusoptions/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] StatusOptions statusOptions)
        {
            if (id != statusOptions._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateStatusOptionsCommand(statusOptions));
            return NoContent();
        }

        // DELETE: api/v1/statusoptions/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteStatusOptionsCommand(id));
            return NoContent();
        }
    }
}


