using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteCallerDetailsCommandHandler : ICommandHandler<DeleteCallerDetailsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteCallerDetailsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteCallerDetailsCommand command)
        {
            var filter = Builders<CallerDetails>.Filter.Eq(n => n.Id, command.Id);
            await _context.CallerDetails.DeleteOneAsync(filter);
        }
    }
}


