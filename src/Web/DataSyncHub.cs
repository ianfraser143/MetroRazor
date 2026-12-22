using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BlazorApp.Web;

[Authorize]
public sealed class DataSyncHub : Hub
{
}
