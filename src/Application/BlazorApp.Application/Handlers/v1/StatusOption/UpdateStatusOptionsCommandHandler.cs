using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateStatusOptionsCommandHandler : ICommandHandler<UpdateStatusOptionsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateStatusOptionsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateStatusOptionsCommand command)
        {
            var filter = Builders<StatusOptions>.Filter.Eq(n => n.Id, command.StatusOptions.Id);
            await _context.StatusOptions.ReplaceOneAsync(filter, command.StatusOptions);
        }
    }
}



