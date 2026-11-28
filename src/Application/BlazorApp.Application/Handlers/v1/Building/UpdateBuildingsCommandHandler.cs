using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateBuildingsCommandHandler : ICommandHandler<UpdateBuildingsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateBuildingsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateBuildingsCommand command)
        {
            var filter = Builders<Buildings>.Filter.Eq(n => n.Id, command.Buildings.Id);
            await _context.Buildings.ReplaceOneAsync(filter, command.Buildings);
        }
    }
}


