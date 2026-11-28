using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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


