using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateNimsCommandHandler : ICommandHandler<UpdateNimsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateNimsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateNimsCommand command)
        {
            var filter = Builders<Nims>.Filter.Eq(n => n.Id, command.Nims.Id);
            await _context.Nims.ReplaceOneAsync(filter, command.Nims);
        }
    }
}


