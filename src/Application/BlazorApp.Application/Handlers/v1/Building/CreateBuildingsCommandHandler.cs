using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateBuildingsCommandHandler : ICommandHandler<CreateBuildingsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateBuildingsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateBuildingsCommand command)
        {
            // Insert the new Buildings document into the collection
            await _context.Buildings.InsertOneAsync(command.Buildings);
        }
    }
}

