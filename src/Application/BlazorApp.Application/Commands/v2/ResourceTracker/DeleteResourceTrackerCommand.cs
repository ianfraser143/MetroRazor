using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteResourceTrackerCommand : ICommand
    {
        public string Id { get; }
        public DeleteResourceTrackerCommand(string id) => Id = id;
    }
}