using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteEventsCommandHandler : ICommandHandler<DeleteEventsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteEventsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteEventsCommand command)
        {
            var filter = Builders<Events>.Filter.Eq(n => n.Id, command.Id);
            await _context.Events.DeleteOneAsync(filter);
        }
    }
}


