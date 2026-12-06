using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateAgenciesResourcesCommandHandler : ICommandHandler<UpdateAgenciesResourcesCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateAgenciesResourcesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateAgenciesResourcesCommand command)
        {
            var filter = Builders<AgenciesResources>.Filter.Eq(n => n.Id, command.AgenciesResources.Id);
            await _context.AgenciesResources.ReplaceOneAsync(filter, command.AgenciesResources);
        }
    }
}
