using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteEventsCommand : ICommand
    {
        public string Id { get; }
        public DeleteEventsCommand(string id) => Id = id;
    }
}

