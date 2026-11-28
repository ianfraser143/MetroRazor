using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateRoomsCommandHandler : ICommandHandler<CreateRoomsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateRoomsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateRoomsCommand command)
        {
            // Insert the new Rooms document into the collection
            await _context.Rooms.InsertOneAsync(command.Rooms);
        }
    }
}

