using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2;

public sealed class CreateTenantsCommand : ICommand
{
    public Tenants Tenant { get; }
    public CreateTenantsCommand(Tenants tenant) => Tenant = tenant;
}
