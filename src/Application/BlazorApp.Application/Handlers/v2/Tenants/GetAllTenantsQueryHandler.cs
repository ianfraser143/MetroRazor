using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2;

public sealed class GetAllTenantsQueryHandler : IQueryHandler<GetAllTenantsQuery, List<Tenants>>
{
    private readonly IApplicationDbContext _context;
    public GetAllTenantsQueryHandler(IApplicationDbContext context) => _context = context;
    public Task<List<Tenants>> HandleAsync(GetAllTenantsQuery query) => _context.GetTenantsRecordsAsync();
}
