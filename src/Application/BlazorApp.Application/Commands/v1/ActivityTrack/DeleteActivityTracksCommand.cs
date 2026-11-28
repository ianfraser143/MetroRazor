using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteActivityTracksCommand : ICommand
    {
        public string Id { get; }
        public DeleteActivityTracksCommand(string id) => Id = id;
    }
}

