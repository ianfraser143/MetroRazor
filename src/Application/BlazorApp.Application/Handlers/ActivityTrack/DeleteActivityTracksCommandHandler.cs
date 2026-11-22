using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


