using BlazorApp.Application.Commands.v1;

using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateEventsCommandHandler : ICommandHandler<UpdateEventsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateEventsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateEventsCommand command)
        {
            var filter = Builders<Events>.Filter.Eq(n => n.Id, command.Events.Id);
            await _context.Events.ReplaceOneAsync(filter, command.Events);
        }
    }
}


