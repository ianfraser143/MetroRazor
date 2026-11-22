using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteNimstypesCommandHandler : ICommandHandler<DeleteNimstypesCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteNimstypesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteNimstypesCommand command)
        {
            var filter = Builders<Nimstypes>.Filter.Eq(n => n.Id, command.Id);
            await _context.Nimstypes.DeleteOneAsync(filter);
        }
    }
}



