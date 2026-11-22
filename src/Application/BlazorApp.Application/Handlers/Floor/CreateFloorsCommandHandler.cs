using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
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

