using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteBuildingsCommand : ICommand
    {
        public string Id { get; }
        public DeleteBuildingsCommand(string id) => Id = id;
    }
}

