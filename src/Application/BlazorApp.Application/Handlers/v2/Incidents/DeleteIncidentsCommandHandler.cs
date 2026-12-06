using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteIncidentsCommandHandler : ICommandHandler<DeleteIncidentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteIncidentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteIncidentsCommand command)
        {
            var filter = Builders<Incidents>.Filter.Eq(n => n.Id, command.Id);
            await _context.Incidents.DeleteOneAsync(filter);
        }
    }
}
