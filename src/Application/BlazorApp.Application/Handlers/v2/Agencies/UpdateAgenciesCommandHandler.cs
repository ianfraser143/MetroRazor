using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateAgenciesCommandHandler : ICommandHandler<UpdateAgenciesCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateAgenciesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateAgenciesCommand command)
        {
            var filter = Builders<Agencies>.Filter.Eq(n => n.Id, command.Agencies.Id);
            await _context.Agencies.ReplaceOneAsync(filter, command.Agencies);
        }
    }
}
