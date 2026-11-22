using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteBuildingTypesCommand : ICommand
    {
        public string Id { get; }
        public DeleteBuildingTypesCommand(string id) => Id = id;
    }
}

