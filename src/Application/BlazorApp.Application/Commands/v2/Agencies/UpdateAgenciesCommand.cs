using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateAgenciesCommand : ICommand
    {
        public Agencies Agencies { get; }
        public UpdateAgenciesCommand(Agencies agencies) => Agencies = agencies;
    }
}