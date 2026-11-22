using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class UpdateSuitesCommandHandler : ICommandHandler<UpdateSuitesCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateSuitesCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateSuitesCommand command)
        {
            var filter = Builders<Suites>.Filter.Eq(n => n.Id, command.Suites.Id);
            await _context.Suites.ReplaceOneAsync(filter, command.Suites);
        }
    }
}


