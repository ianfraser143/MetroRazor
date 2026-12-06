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
    public class DispatchController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public DispatchController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/dispatch
        [HttpGet]
        public async Task<ActionResult<List<Dispatch>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllDispatchQuery());
            return Ok(result);
        }

        // GET: api/v2/dispatch/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<Dispatch>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetDispatchByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/dispatch
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Dispatch item)
        {
            await _bus.SendAsync(new CreateDispatchCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/dispatch/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Dispatch item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateDispatchCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/dispatch/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteDispatchCommand(id));
            return NoContent();
        }
    }
}
