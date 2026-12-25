using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2;

public sealed class DeleteTenantsCommandHandler : ICommandHandler<DeleteTenantsCommand>
{
    private readonly IApplicationDbContext _context;
    public DeleteTenantsCommandHandler(IApplicationDbContext context) => _context = context;
    public async Task HandleAsync(DeleteTenantsCommand command) =>
        await _context.Tenants.DeleteOneAsync(Builders<Tenants>.Filter.Eq(x => x.Id, command.Id));
}
