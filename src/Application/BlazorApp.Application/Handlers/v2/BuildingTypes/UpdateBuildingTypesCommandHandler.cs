using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateBuildingTypesCommandHandler : ICommandHandler<UpdateBuildingTypesCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateBuildingTypesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateBuildingTypesCommand command)
        {
            var filter = Builders<BuildingTypes>.Filter.Eq(n => n.Id, command.BuildingTypes.Id);
            await _context.BuildingTypes.ReplaceOneAsync(filter, command.BuildingTypes);
        }
    }
}
