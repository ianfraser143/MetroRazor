using BlazorApp.Api.Commands;
using BlazorApp.Application.Common.Interfaces;
using LiteBus;

namespace BlazorApp.Api.Handlers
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

