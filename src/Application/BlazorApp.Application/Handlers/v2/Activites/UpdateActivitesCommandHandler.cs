using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateActivitesCommandHandler : ICommandHandler<UpdateActivitesCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateActivitesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateActivitesCommand command)
        {
            var filter = Builders<Activites>.Filter.Eq(n => n.Id, command.Activites.Id);
            await _context.Activites.ReplaceOneAsync(filter, command.Activites);
        }
    }
}
