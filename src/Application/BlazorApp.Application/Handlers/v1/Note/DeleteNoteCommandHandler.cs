using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class DeleteNoteCommandHandler : ICommandHandler<DeleteNoteCommand>
    {
        private readonly IApplicationDbContext _context;
        public DeleteNoteCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(DeleteNoteCommand command)
        {
            var filter = Builders<Notes>.Filter.Eq(n => n.Id, command.Id);
            await _context.Notes.DeleteOneAsync(filter);
        }
    }
}


