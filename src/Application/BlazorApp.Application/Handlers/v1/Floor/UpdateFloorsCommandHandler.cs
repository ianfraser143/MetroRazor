using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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


