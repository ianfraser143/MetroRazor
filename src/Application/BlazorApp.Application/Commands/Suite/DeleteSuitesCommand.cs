using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteSuitesCommand : ICommand
    {
        public string Id { get; }
        public DeleteSuitesCommand(string id) => Id = id;
    }
}

