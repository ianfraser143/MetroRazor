using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteAgenciesResourcesCommand : ICommand
    {
        public string Id { get; }
        public DeleteAgenciesResourcesCommand(string id) => Id = id;
    }
}