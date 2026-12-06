using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateResourceTrackerCommandHandler : ICommandHandler<CreateResourceTrackerCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateResourceTrackerCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateResourceTrackerCommand command)
        {
            // Insert the new ResourceTracker document into the collection
            await _context.ResourceTracker.InsertOneAsync(command.ResourceTracker);
        }
    }
}
