using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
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

