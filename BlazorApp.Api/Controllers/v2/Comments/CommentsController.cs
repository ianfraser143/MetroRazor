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
    public class CommentsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public CommentsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/comments
        [HttpGet]
        public async Task<ActionResult<List<Comments>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllCommentsQuery());
            return Ok(result);
        }

        // GET: api/v2/comments/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<Comments>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetCommentsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/comments
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Comments item)
        {
            await _bus.SendAsync(new CreateCommentsCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/comments/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Comments item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateCommentsCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/comments/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteCommentsCommand(id));
            return NoContent();
        }
    }
}
