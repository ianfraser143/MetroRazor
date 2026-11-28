using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteSuitesCommand : ICommand
    {
        public string Id { get; }
        public DeleteSuitesCommand(string id) => Id = id;
    }
}

