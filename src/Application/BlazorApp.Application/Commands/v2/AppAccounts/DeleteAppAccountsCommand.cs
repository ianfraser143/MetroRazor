using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class DeleteAppAccountsCommand : ICommand
    {
        public string Id { get; }
        public DeleteAppAccountsCommand(string id) => Id = id;
    }
}