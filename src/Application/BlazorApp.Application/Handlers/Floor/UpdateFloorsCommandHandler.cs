using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class UpdateFloorsCommandHandler : ICommandHandler<UpdateFloorsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateFloorsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateFloorsCommand command)
        {
            var filter = Builders<Floors>.Filter.Eq(n => n.Id, command.Floors.Id);
            await _context.Floors.ReplaceOneAsync(filter, command.Floors);
        }
    }
}


