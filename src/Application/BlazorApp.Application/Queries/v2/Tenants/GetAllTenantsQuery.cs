using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2;

public sealed class GetAllTenantsQuery : IQuery<List<Tenants>>;
