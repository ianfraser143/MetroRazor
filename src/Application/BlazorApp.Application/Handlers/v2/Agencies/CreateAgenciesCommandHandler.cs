using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateAgenciesCommandHandler : ICommandHandler<CreateAgenciesCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateAgenciesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateAgenciesCommand command)
        {
            // Insert the new Agencies document into the collection
            await _context.Agencies.InsertOneAsync(command.Agencies);
        }
    }
}
