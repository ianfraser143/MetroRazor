using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;

using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Room
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public RoomsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/rooms
        [HttpGet]
        public async Task<ActionResult<List<Rooms>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllRoomsQuery());
            return Ok(result);
        }

        // GET: api/v1/rooms/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Rooms>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetRoomsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/rooms
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Rooms rooms)
        {
            await _bus.SendAsync(new CreateRoomsCommand(rooms));
            return CreatedAtAction(nameof(GetById), new { id = rooms._id }, null);
        }

        // PUT: api/v1/rooms/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Rooms rooms)
        {
            if (id != rooms._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateRoomsCommand(rooms));
            return NoContent();
        }

        // DELETE: api/v1/rooms/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteRoomsCommand(id));
            return NoContent();
        }
    }
}


