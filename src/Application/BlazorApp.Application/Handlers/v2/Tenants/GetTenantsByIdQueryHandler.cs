using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2;

public sealed class GetTenantsByIdQueryHandler : IQueryHandler<GetTenantsByIdQuery, Tenants?>
{
    private readonly IApplicationDbContext _context;
    public GetTenantsByIdQueryHandler(IApplicationDbContext context) => _context = context;
    public Task<Tenants?> HandleAsync(GetTenantsByIdQuery query) =>
        _context.Tenants.Find(Builders<Tenants>.Filter.Eq(x => x.Id, query.Id)).FirstOrDefaultAsync();
}
