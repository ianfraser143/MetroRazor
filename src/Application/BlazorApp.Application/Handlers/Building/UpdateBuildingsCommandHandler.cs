using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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


