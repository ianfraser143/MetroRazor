using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteStatusOptionsCommand : ICommand
    {
        public string Id { get; }
        public DeleteStatusOptionsCommand(string id) => Id = id;
    }
}


