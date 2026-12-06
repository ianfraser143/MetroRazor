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
    public class RecordStatusController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public RecordStatusController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/recordstatus
        [HttpGet]
        public async Task<ActionResult<List<RecordStatus>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllRecordStatusQuery());
            return Ok(result);
        }

        // GET: api/v2/recordstatus/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<RecordStatus>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetRecordStatusByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/recordstatus
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] RecordStatus item)
        {
            await _bus.SendAsync(new CreateRecordStatusCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/recordstatus/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] RecordStatus item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateRecordStatusCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/recordstatus/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteRecordStatusCommand(id));
            return NoContent();
        }
    }
}
