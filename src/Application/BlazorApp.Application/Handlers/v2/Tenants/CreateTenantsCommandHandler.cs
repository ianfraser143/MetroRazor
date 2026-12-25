using BlazorApp.Application.Commands.v2;
using BlazorApp.Application.Common.v2.Interfaces;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2;

public sealed class CreateTenantsCommandHandler : ICommandHandler<CreateTenantsCommand>
{
    private readonly IApplicationDbContext _context;
    public CreateTenantsCommandHandler(IApplicationDbContext context) => _context = context;
    public async Task HandleAsync(CreateTenantsCommand command) => await _context.Tenants.InsertOneAsync(command.Tenant);
}
