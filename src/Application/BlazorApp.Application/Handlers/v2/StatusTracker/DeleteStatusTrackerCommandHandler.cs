using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteStatusTrackerCommandHandler : ICommandHandler<DeleteStatusTrackerCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteStatusTrackerCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteStatusTrackerCommand command)
        {
            var filter = Builders<StatusTracker>.Filter.Eq(n => n.Id, command.Id);
            await _context.StatusTracker.DeleteOneAsync(filter);
        }
    }
}
