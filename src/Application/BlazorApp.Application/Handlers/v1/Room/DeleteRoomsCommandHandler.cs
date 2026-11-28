using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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


