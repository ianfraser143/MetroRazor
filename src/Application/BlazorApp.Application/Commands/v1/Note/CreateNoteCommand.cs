using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateNoteCommand : ICommand
    {
        public Notes Note { get; }
        public CreateNoteCommand(Notes notes) => Note = notes;
    }
}


