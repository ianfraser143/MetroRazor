using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateBuildingsCommandHandler : ICommandHandler<CreateBuildingsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateBuildingsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateBuildingsCommand command)
        {
            command.Buildings.UpdateBuildingTypeIds();
            // Insert the new Buildings document into the collection
            await _context.Buildings.InsertOneAsync(command.Buildings);
        }
    }
}
