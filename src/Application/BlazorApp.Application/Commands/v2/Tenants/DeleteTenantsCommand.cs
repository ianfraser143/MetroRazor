using LiteBus;

namespace BlazorApp.Application.Commands.v2;

public sealed class DeleteTenantsCommand : ICommand
{
    public string Id { get; }
    public DeleteTenantsCommand(string id) => Id = id;
}
