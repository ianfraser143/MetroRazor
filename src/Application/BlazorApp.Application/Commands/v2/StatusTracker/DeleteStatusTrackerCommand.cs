using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteStatusTrackerCommand : ICommand
    {
        public string Id { get; }
        public DeleteStatusTrackerCommand(string id) => Id = id;
    }
}