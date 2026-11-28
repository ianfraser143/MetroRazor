using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class DeleteBranchsCommand : ICommand
    {
        public string Id { get; }
        public DeleteBranchsCommand(string id) => Id = id;
    }
}


