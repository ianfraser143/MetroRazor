using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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



