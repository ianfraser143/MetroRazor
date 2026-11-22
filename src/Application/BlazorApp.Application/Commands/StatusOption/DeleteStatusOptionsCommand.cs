using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteStatusOptionsCommand : ICommand
    {
        public string Id { get; }
        public DeleteStatusOptionsCommand(string id) => Id = id;
    }
}


