using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteNoteCommand : ICommand
    {
        public string Id { get; }
        public DeleteNoteCommand(string id) => Id = id;
    }
}

