using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateActivitysCommandHandler : ICommandHandler<UpdateActivitysCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateActivitysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateActivitysCommand command)
        {
            var filter = Builders<Activitys>.Filter.Eq(n => n.Id, command.Activities.Id);
            await _context.Activities.ReplaceOneAsync(filter, command.Activities);
        }
    }
}



