using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteSuitesCommandHandler : ICommandHandler<DeleteSuitesCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteSuitesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteSuitesCommand command)
        {
            var filter = Builders<Suites>.Filter.Eq(n => n.Id, command.Id);
            await _context.Suites.DeleteOneAsync(filter);
        }
    }
}


