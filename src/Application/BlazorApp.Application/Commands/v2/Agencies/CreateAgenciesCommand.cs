using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateAgenciesCommand : ICommand
    {
        public Agencies Agencies { get; }
        public CreateAgenciesCommand(Agencies agencies) => Agencies = agencies;
    }
}