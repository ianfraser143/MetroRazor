using Asp.Versioning;
using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Queries.v1;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Api.Controllers.v1.Branch
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BranchsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public BranchsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v1/branchs
        [HttpGet]
        public async Task<ActionResult<List<Branchs>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllBranchsQuery());
            return Ok(result);
        }

        // GET: api/v1/branchs/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Branchs>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetBranchsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v1/branchs    
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Branchs branchs)
        {
            await _bus.SendAsync(new CreateBranchsCommand(branchs));
            return CreatedAtAction(nameof(GetById), new { id = branchs._id }, null);
        }

        // PUT: api/v1/branchs/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Branchs branchs)
        {
            if (id != branchs._id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateBranchsCommand(branchs));
            return NoContent();
        }

        // DELETE: api/v1/branchs/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteBranchsCommand(id));
            return NoContent();
        }
    }
}


