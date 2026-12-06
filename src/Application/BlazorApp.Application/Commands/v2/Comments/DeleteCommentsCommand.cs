using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteCommentsCommand : ICommand
    {
        public string Id { get; }
        public DeleteCommentsCommand(string id) => Id = id;
    }
}
