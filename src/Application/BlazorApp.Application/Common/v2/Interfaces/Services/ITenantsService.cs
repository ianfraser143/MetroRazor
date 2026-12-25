#nullable enable
using BlazorApp.Domain.Models.v2;

namespace BlazorApp.Application.Common.v2.Interfaces.Services;

public interface ITenantsService
{
    List<Tenants> Get();
    Tenants? Get(string id);
    Tenants Create(Tenants tenant);
    void Update(string id, Tenants updatedTenant);
    void Delete(Tenants tenantForDeletion);
    void Delete(string id);
}
