using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateIncidentsCommandHandler : ICommandHandler<CreateIncidentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateIncidentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateIncidentsCommand command)
        {
            // Insert the new Incidents document into the collection
            await _context.Incidents.InsertOneAsync(command.Incidents);
        }
    }
}
