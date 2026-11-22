using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteFloorsCommand : ICommand
    {
        public string Id { get; }
        public DeleteFloorsCommand(string id) => Id = id;
    }
}

