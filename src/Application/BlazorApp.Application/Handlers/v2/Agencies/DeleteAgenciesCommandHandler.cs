using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteAgenciesCommandHandler : ICommandHandler<DeleteAgenciesCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteAgenciesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteAgenciesCommand command)
        {
            var filter = Builders<Agencies>.Filter.Eq(n => n.Id, command.Id);
            await _context.Agencies.DeleteOneAsync(filter);
        }
    }
}
