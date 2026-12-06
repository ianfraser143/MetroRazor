using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteDispatchCommandHandler : ICommandHandler<DeleteDispatchCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteDispatchCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteDispatchCommand command)
        {
            var filter = Builders<Dispatch>.Filter.Eq(n => n.Id, command.Id);
            await _context.Dispatch.DeleteOneAsync(filter);
        }
    }
}
