using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class UpdateRespondentsCommandHandler : ICommandHandler<UpdateRespondentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateRespondentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateRespondentsCommand command)
        {
            var filter = Builders<Respondents>.Filter.Eq(n => n.Id, command.Respondents.Id);
            await _context.Respondents.ReplaceOneAsync(filter, command.Respondents);
        }
    }
}


