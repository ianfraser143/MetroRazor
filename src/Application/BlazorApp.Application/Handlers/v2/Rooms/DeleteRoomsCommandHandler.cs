using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteRoomsCommandHandler : ICommandHandler<DeleteRoomsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteRoomsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteRoomsCommand command)
        {
            var filter = Builders<Rooms>.Filter.Eq(n => n.Id, command.Id);
            await _context.Rooms.DeleteOneAsync(filter);
        }
    }
}
