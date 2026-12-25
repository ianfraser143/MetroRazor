#nullable enable
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using MongoDB.Driver;

namespace BlazorApp.Application.Services.v2;

public sealed class TenantsService : ITenantsService
{
    private readonly IApplicationDbContext _context;

    public TenantsService(IApplicationDbContext context) => _context = context;

    public List<Tenants> Get() => _context.Tenants.Find(FilterDefinition<Tenants>.Empty).ToList();

    public Tenants? Get(string id) => _context.Tenants.Find(x => x.Id == id).FirstOrDefault();

    public Tenants Create(Tenants tenant)
    {
        _context.Tenants.InsertOne(tenant);
        return tenant;
    }

    public void Update(string id, Tenants updatedTenant) => _context.Tenants.ReplaceOne(x => x.Id == id, updatedTenant);

    public void Delete(Tenants tenantForDeletion)
    {
        if (!string.IsNullOrWhiteSpace(tenantForDeletion.Id))
            Delete(tenantForDeletion.Id);
    }

    public void Delete(string id) => _context.Tenants.DeleteOne(x => x.Id == id);
}
