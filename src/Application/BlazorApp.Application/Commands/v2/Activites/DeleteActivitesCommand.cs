using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteActivitesCommand : ICommand
    {
        public string Id { get; }
        public DeleteActivitesCommand(string id) => Id = id;
    }
}