using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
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
