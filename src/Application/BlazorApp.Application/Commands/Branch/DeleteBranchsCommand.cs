using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class DeleteBranchsCommand : ICommand
    {
        public string Id { get; }
        public DeleteBranchsCommand(string id) => Id = id;
    }
}


