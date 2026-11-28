using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateAgencysCommandHandler : ICommandHandler<UpdateAgencysCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateAgencysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateAgencysCommand command)
        {
            var filter = Builders<Agencys>.Filter.Eq(n => n.Id, command.Agencys.Id);
            await _context.Agencys.ReplaceOneAsync(filter, command.Agencys);
        }
    }
}



