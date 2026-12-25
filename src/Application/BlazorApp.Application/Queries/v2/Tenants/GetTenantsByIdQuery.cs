using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2;

public sealed class GetTenantsByIdQuery : IQuery<Tenants?>
{
    public string Id { get; }
    public GetTenantsByIdQuery(string id) => Id = id;
}
