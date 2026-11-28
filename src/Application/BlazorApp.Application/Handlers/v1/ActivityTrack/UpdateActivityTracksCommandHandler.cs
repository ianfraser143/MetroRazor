using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateActivityTracksCommandHandler : ICommandHandler<UpdateActivityTracksCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateActivityTracksCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateActivityTracksCommand command)
        {
            var filter = Builders<ActivityTracks>.Filter.Eq(n => n.Id, command.ActivityTracks.Id);
            await _context.ActivityTracks.ReplaceOneAsync(filter, command.ActivityTracks);
        }
    }
}


