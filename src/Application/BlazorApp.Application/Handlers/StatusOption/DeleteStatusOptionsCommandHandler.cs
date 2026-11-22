using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteStatusOptionsCommandHandler : ICommandHandler<DeleteStatusOptionsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteStatusOptionsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteStatusOptionsCommand command)
        {
            var filter = Builders<StatusOptions>.Filter.Eq(n => n.Id, command.Id);
            await _context.StatusOptions.DeleteOneAsync(filter);
        }
    }
}



