using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteAgenciesCommand : ICommand
    {
        public string Id { get; }
        public DeleteAgenciesCommand(string id) => Id = id;
    }
}