using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


