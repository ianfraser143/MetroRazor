using BlazorApp.Application.Commands.v1;

using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteEventsCommandHandler : ICommandHandler<DeleteEventsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteEventsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteEventsCommand command)
        {
            var filter = Builders<Events>.Filter.Eq(n => n.Id, command.Id);
            await _context.Events.DeleteOneAsync(filter);
        }
    }
}


