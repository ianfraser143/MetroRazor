using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateAreaStatusCommandHandler : ICommandHandler<UpdateAreaStatusCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateAreaStatusCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateAreaStatusCommand command)
        {
            var filter = Builders<AreaStatus>.Filter.Eq(n => n.Id, command.AreaStatus.Id);
            await _context.AreaStatus.ReplaceOneAsync(filter, command.AreaStatus);
        }
    }
}
