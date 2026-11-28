using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateSuitesCommandHandler : ICommandHandler<UpdateSuitesCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateSuitesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateSuitesCommand command)
        {
            var filter = Builders<Suites>.Filter.Eq(n => n.Id, command.Suites.Id);
            await _context.Suites.ReplaceOneAsync(filter, command.Suites);
        }
    }
}


