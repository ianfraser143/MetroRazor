using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteRoomsCommand : ICommand
    {
        public string Id { get; }
        public DeleteRoomsCommand(string id) => Id = id;
    }
}