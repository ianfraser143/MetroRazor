using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Suite
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class SuitesController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public SuitesController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/suites
        [HttpGet]
        public async Task<ActionResult<List<Suites>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllSuitesQuery());
            return Ok(result);
        }

        // GET: api/suites/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Suites>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetSuitesByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/suites
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Suites suites)
        {
            await _bus.SendAsync(new CreateSuitesCommand(suites));
            return CreatedAtAction(nameof(GetById), new { id = suites._id }, null);
        }

        // PUT: api/suites/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Suites suites)
        {
            if (id != suites._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateSuitesCommand(suites));
            return NoContent();
        }

        // DELETE: api/suites/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteSuitesCommand(id));
            return NoContent();
        }
    }
}


