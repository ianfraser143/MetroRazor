using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v2
{
    [ApiController]
    [Route("api/[controller]")]
    public class CallerDetailsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public CallerDetailsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/callerdetails   
        [HttpGet]
        public async Task<ActionResult<List<CallerDetails>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllCallerDetailsQuery());
            return Ok(result);
        }

        // GET: api/callerdetails/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CallerDetails>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetCallerDetailsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/callerdetails
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CallerDetails callerDetails)
        {
            await _bus.SendAsync(new CreateCallerDetailsCommand(callerDetails));
            return CreatedAtAction(nameof(GetById), new { id = callerDetails._id }, null);
        }

        // PUT: api/callerdetails/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] CallerDetails callerDetails)
        {
            if (id != callerDetails._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateCallerDetailsCommand(callerDetails));
            return NoContent();
        }

        // DELETE: api/callerdetails/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteCallerDetailsCommand(id));
            return NoContent();
        }
    }
}


