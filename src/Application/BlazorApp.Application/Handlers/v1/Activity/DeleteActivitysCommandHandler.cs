using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteActivitysCommandHandler : ICommandHandler<DeleteActivitysCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteActivitysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteActivitysCommand command)
        {
            var filter = Builders<Activitys>.Filter.Eq(n => n.Id, command.Id);
            await _context.Activities.DeleteOneAsync(filter);
        }
    }
}



