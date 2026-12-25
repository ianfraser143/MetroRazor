using Microsoft.AspNetCore.Authorization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;

namespace BlazorApp.Web;

[Authorize(Policy = "DataSyncClient")]
public sealed class DataSyncHub : Hub
{
}

public sealed class DataSyncConnectionKey
{
    public string Value { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    public bool Matches(string? candidate)
    {
        if (candidate is null)
            return false;

        var expectedBytes = Encoding.UTF8.GetBytes(Value);
        var candidateBytes = Encoding.UTF8.GetBytes(candidate);
        return expectedBytes.Length == candidateBytes.Length &&
            CryptographicOperations.FixedTimeEquals(expectedBytes, candidateBytes);
    }
}

public sealed class DataSyncClientRequirement : IAuthorizationRequirement;

public sealed class DataSyncClientAuthorizationHandler(DataSyncConnectionKey connectionKey)
    : AuthorizationHandler<DataSyncClientRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        DataSyncClientRequirement requirement)
    {
        if (context.Resource is HttpContext httpContext)
        {
            var authorizationHeader = httpContext.Request.Headers.Authorization.ToString();
            var token = authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? authorizationHeader["Bearer ".Length..]
                : httpContext.Request.Query["access_token"].FirstOrDefault();

            if (connectionKey.Matches(token))
                context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
