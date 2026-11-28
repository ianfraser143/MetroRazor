using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteActivityTracksCommandHandler : ICommandHandler<DeleteActivityTracksCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteActivityTracksCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteActivityTracksCommand command)
        {
            var filter = Builders<ActivityTracks>.Filter.Eq(n => n.Id, command.Id);
            await _context.ActivityTracks.DeleteOneAsync(filter);
        }
    }
}


