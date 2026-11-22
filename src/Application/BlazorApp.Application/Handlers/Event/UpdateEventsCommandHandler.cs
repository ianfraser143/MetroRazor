using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class UpdateEventsCommandHandler : ICommandHandler<UpdateEventsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateEventsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateEventsCommand command)
        {
            var filter = Builders<Events>.Filter.Eq(n => n.Id, command.Events.Id);
            await _context.Events.ReplaceOneAsync(filter, command.Events);
        }
    }
}


