using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteAreaStatusCommandHandler : ICommandHandler<DeleteAreaStatusCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteAreaStatusCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteAreaStatusCommand command)
        {
            var filter = Builders<AreaStatus>.Filter.Eq(n => n.Id, command.Id);
            await _context.AreaStatus.DeleteOneAsync(filter);
        }
    }
}
