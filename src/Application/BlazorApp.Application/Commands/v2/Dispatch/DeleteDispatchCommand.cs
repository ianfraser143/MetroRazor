using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteDispatchCommand : ICommand
    {
        public string Id { get; }
        public DeleteDispatchCommand(string id) => Id = id;
    }
}
