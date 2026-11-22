using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class UpdateStatusOptionsCommandHandler : ICommandHandler<UpdateStatusOptionsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateStatusOptionsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateStatusOptionsCommand command)
        {
            var filter = Builders<StatusOptions>.Filter.Eq(n => n.Id, command.StatusOptions.Id);
            await _context.StatusOptions.ReplaceOneAsync(filter, command.StatusOptions);
        }
    }
}



