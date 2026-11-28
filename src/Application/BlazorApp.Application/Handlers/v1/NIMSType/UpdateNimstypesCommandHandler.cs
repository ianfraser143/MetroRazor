using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateNimstypesCommandHandler : ICommandHandler<UpdateNimstypesCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateNimstypesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateNimstypesCommand command)
        {
            var filter = Builders<Nimstypes>.Filter.Eq(n => n.Id, command.Nimstypes.Id);
            await _context.Nimstypes.ReplaceOneAsync(filter, command.Nimstypes);
        }
    }
}



