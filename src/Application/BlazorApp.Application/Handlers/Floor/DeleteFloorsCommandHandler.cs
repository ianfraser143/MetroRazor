using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteFloorsCommandHandler : ICommandHandler<DeleteFloorsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteFloorsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteFloorsCommand command)
        {
            var filter = Builders<Floors>.Filter.Eq(n => n.Id, command.Id);
            await _context.Floors.DeleteOneAsync(filter);
        }
    }
}


