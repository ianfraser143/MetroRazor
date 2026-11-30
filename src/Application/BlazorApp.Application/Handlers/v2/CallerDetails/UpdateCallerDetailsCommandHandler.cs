using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateCallerDetailsCommandHandler : ICommandHandler<UpdateCallerDetailsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateCallerDetailsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateCallerDetailsCommand command)
        {
            var filter = Builders<CallerDetails>.Filter.Eq(n => n.Id, command.CallerDetails.Id);
            await _context.CallerDetails.ReplaceOneAsync(filter, command.CallerDetails);
        }
    }
}


