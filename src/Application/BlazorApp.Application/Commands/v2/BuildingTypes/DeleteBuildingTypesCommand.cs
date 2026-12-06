using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteBuildingTypesCommand : ICommand
    {
        public string Id { get; }
        public DeleteBuildingTypesCommand(string id) => Id = id;
    }
}