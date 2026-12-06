using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class UpdateCommentsCommandHandler : ICommandHandler<UpdateCommentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateCommentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateCommentsCommand command)
        {
            var filter = Builders<Comments>.Filter.Eq(n => n.Id, command.Comments.Id);
            await _context.Comments.ReplaceOneAsync(filter, command.Comments);
        }
    }
}
