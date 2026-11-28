using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteNimsCommandHandler : ICommandHandler<DeleteNimsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteNimsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteNimsCommand command)
        {
            var filter = Builders<Nims>.Filter.Eq(n => n.Id, command.Id);
            await _context.Nims.DeleteOneAsync(filter);
        }
    }
}


