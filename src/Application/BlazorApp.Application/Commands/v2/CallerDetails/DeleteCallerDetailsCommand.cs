using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteCallerDetailsCommand : ICommand
    {
        public string Id { get; }
        public DeleteCallerDetailsCommand(string id) => Id = id;
    }
}

