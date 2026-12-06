using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateStatusTrackerCommandHandler : ICommandHandler<CreateStatusTrackerCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateStatusTrackerCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateStatusTrackerCommand command)
        {
            // Insert the new StatusTracker document into the collection
            await _context.StatusTracker.InsertOneAsync(command.StatusTracker);
        }
    }
}
