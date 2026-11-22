using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Application.Queries;

using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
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



