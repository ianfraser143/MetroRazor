using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteStatusOptionsCommandHandler : ICommandHandler<DeleteStatusOptionsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteStatusOptionsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteStatusOptionsCommand command)
        {
            var filter = Builders<StatusOptions>.Filter.Eq(n => n.Id, command.Id);
            await _context.StatusOptions.DeleteOneAsync(filter);
        }
    }
}



