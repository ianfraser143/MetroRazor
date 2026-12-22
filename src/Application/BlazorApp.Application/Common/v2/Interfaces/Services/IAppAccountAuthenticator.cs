using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services;

public interface IAppAccountAuthenticator
{
    Task<AppAccounts?> AuthenticateAsync(
        string identifier,
        string password,
        CancellationToken cancellationToken = default);
}
