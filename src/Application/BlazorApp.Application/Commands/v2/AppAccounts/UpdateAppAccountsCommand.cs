using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateAppAccountsCommand : ICommand
    {
        public AppAccounts AppAccounts { get; }
        public UpdateAppAccountsCommand(AppAccounts appAccounts) => AppAccounts = appAccounts;
    }
}