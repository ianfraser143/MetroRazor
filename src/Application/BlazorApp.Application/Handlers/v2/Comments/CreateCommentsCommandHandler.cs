using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class CreateCommentsCommandHandler : ICommandHandler<CreateCommentsCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateCommentsCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateCommentsCommand command)
        {
            // Insert the new Comments document into the collection
            await _context.Comments.InsertOneAsync(command.Comments);
        }
    }
}
