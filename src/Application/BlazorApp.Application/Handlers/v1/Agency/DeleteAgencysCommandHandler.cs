using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteAgencysCommandHandler : ICommandHandler<DeleteAgencysCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteAgencysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteAgencysCommand command)
        {
            var filter = Builders<Agencys>.Filter.Eq(n => n.Id, command.Id);
            await _context.Agencys.DeleteOneAsync(filter);
        }
    }
}



