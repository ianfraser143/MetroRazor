using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteActivitysCommand : ICommand
    {
        public string Id { get; }
        public DeleteActivitysCommand(string id) => Id = id;
    }
}


