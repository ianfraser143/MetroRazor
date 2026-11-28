using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using BlazorApp.Domain.Models.v1;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v1
{
    public class UpdateNoteCommandHandler : ICommandHandler<UpdateNoteCommand>
    {
        private readonly IApplicationDbContext _context;
        public UpdateNoteCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(UpdateNoteCommand command)
        {
            var filter = Builders<Notes>.Filter.Eq(n => n.Id, command.Note.Id);
            await _context.Notes.ReplaceOneAsync(filter, command.Note);
        }
    }
}


