using BlazorApp.Application.Commands.v1;
using BlazorApp.Application.Common.v1.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v1
{
    public class CreateNoteCommandHandler : ICommandHandler<CreateNoteCommand>
    {
        private readonly IApplicationDbContext _context;
        public CreateNoteCommandHandler(IApplicationDbContext context) => _context = context;

        public async Task HandleAsync(CreateNoteCommand command)
        {
            // Insert the new NIMS document into the collection
            await _context.Notes.InsertOneAsync(command.Note);
        }
    }
}

