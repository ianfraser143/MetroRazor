using BlazorApp.Application.Commands.v1;

using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateEventsCommandHandler : ICommandHandler<CreateEventsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateEventsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateEventsCommand command)
        {
            // Insert the new Events document into the collection
            await _context.Events.InsertOneAsync(command.Events);
        }
    }
}

