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
    public class NFIRSController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public NFIRSController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/nfirs
        [HttpGet]
        public async Task<ActionResult<List<NFIRS>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllNFIRSQuery());
            return Ok(result);
        }

        // GET: api/v2/nfirs/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<NFIRS>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetNFIRSByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/nfirs
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] NFIRS item)
        {
            await _bus.SendAsync(new CreateNFIRSCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/nfirs/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] NFIRS item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateNFIRSCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/nfirs/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteNFIRSCommand(id));
            return NoContent();
        }
    }
}
