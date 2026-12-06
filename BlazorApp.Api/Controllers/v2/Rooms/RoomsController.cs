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
    public class RoomsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public RoomsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/rooms
        [HttpGet]
        public async Task<ActionResult<List<Rooms>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllRoomsQuery());
            return Ok(result);
        }

        // GET: api/v2/rooms/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<Rooms>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetRoomsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/rooms
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Rooms item)
        {
            await _bus.SendAsync(new CreateRoomsCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/rooms/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Rooms item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateRoomsCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/rooms/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteRoomsCommand(id));
            return NoContent();
        }
    }
}
