using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;

using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.NIMSCategory
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class NimscategorysController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public NimscategorysController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/nimscategorys
        [HttpGet]
        public async Task<ActionResult<List<Nimscategorys>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllNimscategorysQuery());
            return Ok(result);
        }

        // GET: api/v1/nimscategorys/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Nimscategorys>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetNimscategorysByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/nimscategorys
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Nimscategorys nimscategorys)
        {
            await _bus.SendAsync(new CreateNimscategorysCommand(nimscategorys));
            return CreatedAtAction(nameof(GetById), new { id = nimscategorys._id }, null);
        }

        // PUT: api/v1/nimscategorys/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Nimscategorys nimscategorys)
        {
            if (id != nimscategorys._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateNimscategorysCommand(nimscategorys));
            return NoContent();
        }

        // DELETE: api/v1/nimscategorys/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteNimscategorysCommand(id));
            return NoContent();
        }
    }
}


