using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2;

public sealed class UpdateTenantsCommandHandler : ICommandHandler<UpdateTenantsCommand>
{
    private readonly IApplicationDbContext _context;
    public UpdateTenantsCommandHandler(IApplicationDbContext context) => _context = context;
    public async Task HandleAsync(UpdateTenantsCommand command)
    {
        var filter = Builders<Tenants>.Filter.Eq(x => x.Id, command.Tenant.Id);
        await _context.Tenants.ReplaceOneAsync(filter, command.Tenant);
    }
}
