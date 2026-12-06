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
    public class AppAccountsController : ControllerBase
    {
        private readonly ILiteBus _bus;

        public AppAccountsController(ILiteBus bus)
        {
            _bus = bus;
        }

        // GET: api/v2/appaccounts
        [HttpGet]
        public async Task<ActionResult<List<AppAccounts>>> GetAll()
        {
            var result = await _bus.QueryAsync(new GetAllAppAccountsQuery());
            return Ok(result);
        }

        // GET: api/v2/appaccounts/{{id}}
        [HttpGet("{id}")]
        public async Task<ActionResult<AppAccounts>> GetById(string id)
        {
            var result = await _bus.QueryAsync(new GetAppAccountsByIdQuery(id));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // POST: api/v2/appaccounts
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] AppAccounts item)
        {
            await _bus.SendAsync(new CreateAppAccountsCommand(item));
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
        }

        // PUT: api/v2/appaccounts/{{id}}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] AppAccounts item)
        {
            if (id != item.Id)
                return BadRequest("Id mismatch");
            await _bus.SendAsync(new UpdateAppAccountsCommand(item));
            return NoContent();
        }

        // DELETE: api/v2/appaccounts/{{id}}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await _bus.SendAsync(new DeleteAppAccountsCommand(id));
            return NoContent();
        }
    }
}
