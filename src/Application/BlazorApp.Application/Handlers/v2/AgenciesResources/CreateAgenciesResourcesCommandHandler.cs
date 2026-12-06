using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateAgenciesResourcesCommandHandler : ICommandHandler<CreateAgenciesResourcesCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateAgenciesResourcesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateAgenciesResourcesCommand command)
        {
            // Insert the new AgenciesResources document into the collection
            await _context.AgenciesResources.InsertOneAsync(command.AgenciesResources);
        }
    }
}
