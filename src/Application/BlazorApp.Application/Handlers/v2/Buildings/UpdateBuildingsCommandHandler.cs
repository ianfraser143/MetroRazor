using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateBuildingsCommandHandler : ICommandHandler<UpdateBuildingsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateBuildingsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateBuildingsCommand command)
        {
            command.Buildings.UpdateBuildingTypeIds();
            var filter = Builders<Buildings>.Filter.Eq(n => n.Id, command.Buildings.Id);
            await _context.Buildings.ReplaceOneAsync(filter, command.Buildings);
        }
    }
}
