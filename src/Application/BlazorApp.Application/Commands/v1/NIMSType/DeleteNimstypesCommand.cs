using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteNimstypesCommand : ICommand
    {
        public string Id { get; }
        public DeleteNimstypesCommand(string id) => Id = id;
    }
}


