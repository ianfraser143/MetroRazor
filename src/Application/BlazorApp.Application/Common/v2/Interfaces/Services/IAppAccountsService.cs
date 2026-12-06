#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services
{
    public interface IAppAccountsService
    {
        List<AppAccounts> Get();
        AppAccounts? Get(string id);
        AppAccounts Create(AppAccounts appAccounts);
        void Update(string id, AppAccounts updatedAppAccounts);
        void Delete(AppAccounts appAccountsForDeletion);
        void Delete(string id);
    }
}