using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteNimsCommand : ICommand
    {
        public string Id { get; }
        public DeleteNimsCommand(string id) => Id = id;
    }
}

