using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteRoomsCommand : ICommand
    {
        public string Id { get; }
        public DeleteRoomsCommand(string id) => Id = id;
    }
}

