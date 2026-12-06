using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateAgenciesResourcesCommand : ICommand
    {
        public AgenciesResources AgenciesResources { get; }
        public UpdateAgenciesResourcesCommand(AgenciesResources agenciesResources) => AgenciesResources = agenciesResources;
    }
}