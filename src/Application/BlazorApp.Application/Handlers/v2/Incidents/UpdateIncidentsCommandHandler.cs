using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateIncidentsCommandHandler : ICommandHandler<UpdateIncidentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateIncidentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateIncidentsCommand command)
        {
            var filter = Builders<Incidents>.Filter.Eq(n => n.Id, command.Incidents.Id);
            await _context.Incidents.ReplaceOneAsync(filter, command.Incidents);
        }
    }
}
