using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateFloorsCommandHandler : ICommandHandler<CreateFloorsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateFloorsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateFloorsCommand command)
        {
            // Insert the new Floors document into the collection
            await _context.Floors.InsertOneAsync(command.Floors);
        }
    }
}

