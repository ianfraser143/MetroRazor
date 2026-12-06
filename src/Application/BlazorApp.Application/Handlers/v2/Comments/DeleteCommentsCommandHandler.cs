using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class DeleteCommentsCommandHandler : ICommandHandler<DeleteCommentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteCommentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteCommentsCommand command)
        {
            var filter = Builders<Comments>.Filter.Eq(n => n.Id, command.Id);
            await _context.Comments.DeleteOneAsync(filter);
        }
    }
}
