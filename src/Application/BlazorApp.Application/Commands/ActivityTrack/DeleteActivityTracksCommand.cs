using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteActivityTracksCommand : ICommand
    {
        public string Id { get; }
        public DeleteActivityTracksCommand(string id) => Id = id;
    }
}

