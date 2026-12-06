using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;

using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Respondent
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class RespondentsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public RespondentsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/respondents
        [HttpGet]
        public async Task<ActionResult<List<Respondents>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllRespondentsQuery());
            return Ok(result);
        }

        // GET: api/v1/respondents/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Respondents>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetRespondentsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/respondents
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Respondents respondents)
        {
            await _bus.SendAsync(new CreateRespondentsCommand(respondents));
            return CreatedAtAction(nameof(GetById), new { id = respondents._id }, null);
        }

        // PUT: api/v1/respondents/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Respondents respondents)
        {
            if (id != respondents._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateRespondentsCommand(respondents));
            return NoContent();
        }

        // DELETE: api/v1/respondents/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteRespondentsCommand(id));
            return NoContent();
        }
    }
}


