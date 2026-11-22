using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteAgencysCommandHandler : ICommandHandler<DeleteAgencysCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteAgencysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteAgencysCommand command)
        {
            var filter = Builders<Agencys>.Filter.Eq(n => n.Id, command.Id);
            await _context.Agencies.DeleteOneAsync(filter);
        }
    }
}



