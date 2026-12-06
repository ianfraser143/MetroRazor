using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateIncidentsCommand : ICommand
    {
        public Incidents Incidents { get; }
        public UpdateIncidentsCommand(Incidents incidents) => Incidents = incidents;
    }
}