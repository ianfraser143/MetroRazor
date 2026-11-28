using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateNoteCommand : ICommand
    {
        public Notes Note { get; }
        public UpdateNoteCommand(Notes notes) => Note = notes;
    }
}


