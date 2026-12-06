using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Agency
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AgencysController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public AgencysController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/agencys
        [HttpGet]
        public async Task<ActionResult<List<Agencys>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllAgencysQuery());
            return Ok(result);
        }

        // GET: api/v1/agencys/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Agencys>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetAgencysByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/agencys
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Agencys agencys)
        {
            await _bus.SendAsync(new CreateAgencysCommand(agencys));
            return CreatedAtAction(nameof(GetById), new { id = agencys._id }, null);
        }

        // PUT: api/v1/agencys/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Agencys agencys)
        {
            if (id != agencys._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateAgencysCommand(agencys));
            return NoContent();
        }

        // DELETE: api/v1/agencys/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteAgencysCommand(id));
            return NoContent();
        }
    }
}


