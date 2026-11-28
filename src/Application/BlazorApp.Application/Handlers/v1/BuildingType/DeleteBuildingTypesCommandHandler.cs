using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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


