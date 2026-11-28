using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateActivityTracksCommandHandler : ICommandHandler<CreateActivityTracksCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateActivityTracksCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateActivityTracksCommand command)
        {
            // Insert the new ActivityTracks document into the collection
            await _context.ActivityTracks.InsertOneAsync(command.ActivityTracks);
        }
    }
}

