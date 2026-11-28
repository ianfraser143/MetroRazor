using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateRoomsCommandHandler : ICommandHandler<UpdateRoomsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateRoomsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateRoomsCommand command)
        {
            var filter = Builders<Rooms>.Filter.Eq(n => n.Id, command.Rooms.Id);
            await _context.Rooms.ReplaceOneAsync(filter, command.Rooms);
        }
    }
}


