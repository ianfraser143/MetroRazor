using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;

using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.NIMSType
{
    [ApiController]
    [Route("api/[controller]")]
    public class NimstypesController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public NimstypesController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/nimstypes
        [HttpGet]
        public async Task<ActionResult<List<Nimstypes>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllNimstypesQuery());
            return Ok(result);
        }

        // GET: api/nimstypes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Nimstypes>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetNimstypesByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/nimstypes
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Nimstypes nimstypes)
        {
            await _bus.SendAsync(new CreateNimstypesCommand(nimstypes));
            return CreatedAtAction(nameof(GetById), new { id = nimstypes._id }, null);
        }

        // PUT: api/nimstypes/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Nimstypes nimstypes)
        {
            if (id != nimstypes._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateNimstypesCommand(nimstypes));
            return NoContent();
        }

        // DELETE: api/nimstypes/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteNimstypesCommand(id));
            return NoContent();
        }
    }
}


