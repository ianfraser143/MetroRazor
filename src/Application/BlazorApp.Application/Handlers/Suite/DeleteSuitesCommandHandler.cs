using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteSuitesCommandHandler : ICommandHandler<DeleteSuitesCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteSuitesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteSuitesCommand command)
        {
            var filter = Builders<Suites>.Filter.Eq(n => n.Id, command.Id);
            await _context.Suites.DeleteOneAsync(filter);
        }
    }
}


