using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteRespondentsCommand : ICommand
    {
        public string Id { get; }
        public DeleteRespondentsCommand(string id) => Id = id;
    }
}

