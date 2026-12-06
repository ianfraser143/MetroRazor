using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateAppAccountsCommand : ICommand
    {
        public AppAccounts AppAccounts { get; }
        public CreateAppAccountsCommand(AppAccounts appAccounts) => AppAccounts = appAccounts;
    }
}