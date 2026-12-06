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
    public class AreaStatusController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public AreaStatusController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/areastatus
        [HttpGet]
        public async Task<ActionResult<List<AreaStatus>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllAreaStatusQuery());
            return Ok(result);
        }

        // GET: api/v2/areastatus/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<AreaStatus>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetAreaStatusByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/areastatus
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] AreaStatus item)
        {
            await _bus.SendAsync(new CreateAreaStatusCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/areastatus/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] AreaStatus item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateAreaStatusCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/areastatus/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteAreaStatusCommand(id));
            return NoContent();
        }
    }
}
