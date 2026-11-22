using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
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

