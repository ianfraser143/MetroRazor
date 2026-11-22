using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteRespondentsCommand : ICommand
    {
        public string Id { get; }
        public DeleteRespondentsCommand(string id) => Id = id;
    }
}

