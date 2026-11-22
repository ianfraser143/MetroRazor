using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteBuildingsCommandHandler : ICommandHandler<DeleteBuildingsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteBuildingsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteBuildingsCommand command)
        {
            var filter = Builders<Buildings>.Filter.Eq(n => n.Id, command.Id);
            await _context.Buildings.DeleteOneAsync(filter);
        }
    }
}


