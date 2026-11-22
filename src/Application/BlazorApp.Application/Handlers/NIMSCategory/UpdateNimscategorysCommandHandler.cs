using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class UpdateNimscategorysCommandHandler : ICommandHandler<UpdateNimscategorysCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateNimscategorysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateNimscategorysCommand command)
        {
            var filter = Builders<Nimscategorys>.Filter.Eq(n => n.Id, command.Nimscategories.Id);
            await _context.Nimscategories.ReplaceOneAsync(filter, command.Nimscategories);
        }
    }
}





