using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteAreaStatusCommand : ICommand
    {
        public string Id { get; }
        public DeleteAreaStatusCommand(string id) => Id = id;
    }
}