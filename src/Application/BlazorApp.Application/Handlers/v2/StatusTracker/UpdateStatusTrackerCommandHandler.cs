using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateStatusTrackerCommandHandler : ICommandHandler<UpdateStatusTrackerCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateStatusTrackerCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateStatusTrackerCommand command)
        {
            var filter = Builders<StatusTracker>.Filter.Eq(n => n.Id, command.StatusTracker.Id);
            await _context.StatusTracker.ReplaceOneAsync(filter, command.StatusTracker);
        }
    }
}
