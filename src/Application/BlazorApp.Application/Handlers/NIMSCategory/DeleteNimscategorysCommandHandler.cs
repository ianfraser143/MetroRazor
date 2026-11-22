using BlazorApp.Api.Commands;
using BlazorApp.Application.Commands;
using BlazorApp.Application.Common.Interfaces;
using BlazorApp.Web.Data.Models;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers
{
    public class DeleteNimscategorysCommandHandler : ICommandHandler<DeleteNimscategorysCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteNimscategorysCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteNimscategorysCommand command)
        {
            var filter = Builders<Nimscategorys>.Filter.Eq(n => n.Id, command.Id);
            await _context.Nimscategories.DeleteOneAsync(filter);
        }
    }
}





