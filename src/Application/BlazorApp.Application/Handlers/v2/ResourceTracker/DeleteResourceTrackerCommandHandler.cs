using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteResourceTrackerCommandHandler : ICommandHandler<DeleteResourceTrackerCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteResourceTrackerCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteResourceTrackerCommand command)
        {
            var filter = Builders<ResourceTracker>.Filter.Eq(n => n.Id, command.Id);
            await _context.ResourceTracker.DeleteOneAsync(filter);
        }
    }
}
