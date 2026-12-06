using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateResourceTrackerCommandHandler : ICommandHandler<UpdateResourceTrackerCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateResourceTrackerCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateResourceTrackerCommand command)
        {
            var filter = Builders<ResourceTracker>.Filter.Eq(n => n.Id, command.ResourceTracker.Id);
            await _context.ResourceTracker.ReplaceOneAsync(filter, command.ResourceTracker);
        }
    }
}
