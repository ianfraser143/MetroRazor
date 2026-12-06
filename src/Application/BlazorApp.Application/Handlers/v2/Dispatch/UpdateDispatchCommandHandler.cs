using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateDispatchCommandHandler : ICommandHandler<UpdateDispatchCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateDispatchCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateDispatchCommand command)
        {
            var filter = Builders<Dispatch>.Filter.Eq(n => n.Id, command.Dispatch.Id);
            await _context.Dispatch.ReplaceOneAsync(filter, command.Dispatch);
        }
    }
}
