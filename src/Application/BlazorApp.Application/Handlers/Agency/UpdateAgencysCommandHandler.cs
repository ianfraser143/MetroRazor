using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class UpdateAgencysCommandHandler : ICommandHandler<UpdateAgencysCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateAgencysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateAgencysCommand command)
        {
            var filter = Builders<Agencys>.Filter.Eq(n => n.Id, command.Agencies.Id);
            await _context.Agencies.ReplaceOneAsync(filter, command.Agencies);
        }
    }
}



