using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteIncidentsCommand : ICommand
    {
        public string Id { get; }
        public DeleteIncidentsCommand(string id) => Id = id;
    }
}