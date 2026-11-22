using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


