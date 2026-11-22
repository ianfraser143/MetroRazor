using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteBuildingTypesCommandHandler : ICommandHandler<DeleteBuildingTypesCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteBuildingTypesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteBuildingTypesCommand command)
        {
            var filter = Builders<BuildingTypes>.Filter.Eq(n => n.Id, command.Id);
            await _context.BuildingTypes.DeleteOneAsync(filter);
        }
    }
}


