using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateBuildingTypesCommandHandler : ICommandHandler<CreateBuildingTypesCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateBuildingTypesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateBuildingTypesCommand command)
        {
            // Insert the new BuildingTypes document into the collection
            await _context.BuildingTypes.InsertOneAsync(command.BuildingTypes);
        }
    }
}

