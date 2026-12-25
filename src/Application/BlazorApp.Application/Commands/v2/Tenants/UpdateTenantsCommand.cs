using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2;

public sealed class UpdateTenantsCommand : ICommand
{
    public Tenants Tenant { get; }
    public UpdateTenantsCommand(Tenants tenant) => Tenant = tenant;
}
