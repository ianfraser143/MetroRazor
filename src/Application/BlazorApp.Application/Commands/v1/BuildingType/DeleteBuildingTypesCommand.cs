using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteBuildingTypesCommand : ICommand
    {
        public string Id { get; }
        public DeleteBuildingTypesCommand(string id) => Id = id;
    }
}

