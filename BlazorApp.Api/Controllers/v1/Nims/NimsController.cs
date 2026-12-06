using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;

using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class NimsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public NimsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/nims
        [HttpGet]
        public async Task<ActionResult<List<Nims>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllNimsQuery());
            return Ok(result);
        }

        // GET: api/v1/nims/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Nims>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetNimsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/nims
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Nims nims)
        {
            await _bus.SendAsync(new CreateNimsCommand(nims));
            return CreatedAtAction(nameof(GetById), new { id = nims._id }, null);
        }

        // PUT: api/v1/nims/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Nims nims)
        {
            if (id != nims._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateNimsCommand(nims));
            return NoContent();
        }

        // DELETE: api/v1/nims/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteNimsCommand(id));
            return NoContent();
        }
    }
}


