using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteActivitysCommand : ICommand
    {
        public string Id { get; }
        public DeleteActivitysCommand(string id) => Id = id;
    }
}


