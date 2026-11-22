using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


