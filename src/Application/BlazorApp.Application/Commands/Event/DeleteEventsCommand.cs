using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteEventsCommand : ICommand
    {
        public string Id { get; }
        public DeleteEventsCommand(string id) => Id = id;
    }
}

