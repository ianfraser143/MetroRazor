using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


