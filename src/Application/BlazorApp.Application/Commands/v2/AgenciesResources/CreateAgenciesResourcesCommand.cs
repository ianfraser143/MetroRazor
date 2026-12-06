using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateAgenciesResourcesCommand : ICommand
    {
        public AgenciesResources AgenciesResources { get; }
        public CreateAgenciesResourcesCommand(AgenciesResources agenciesResources) => AgenciesResources = agenciesResources;
    }
}