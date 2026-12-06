using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteAgenciesResourcesCommandHandler : ICommandHandler<DeleteAgenciesResourcesCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteAgenciesResourcesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteAgenciesResourcesCommand command)
        {
            var filter = Builders<AgenciesResources>.Filter.Eq(n => n.Id, command.Id);
            await _context.AgenciesResources.DeleteOneAsync(filter);
        }
    }
}
