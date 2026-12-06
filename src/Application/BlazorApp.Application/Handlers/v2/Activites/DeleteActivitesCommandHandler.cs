using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteActivitesCommandHandler : ICommandHandler<DeleteActivitesCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteActivitesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteActivitesCommand command)
        {
            var filter = Builders<Activites>.Filter.Eq(n => n.Id, command.Id);
            await _context.Activites.DeleteOneAsync(filter);
        }
    }
}
