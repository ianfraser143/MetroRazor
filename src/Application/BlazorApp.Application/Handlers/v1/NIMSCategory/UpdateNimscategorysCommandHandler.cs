using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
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





