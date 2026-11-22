using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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



