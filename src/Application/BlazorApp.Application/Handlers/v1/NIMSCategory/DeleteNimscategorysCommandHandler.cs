using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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





