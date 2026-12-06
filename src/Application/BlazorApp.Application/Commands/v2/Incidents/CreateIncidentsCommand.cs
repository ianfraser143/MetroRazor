using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateIncidentsCommand : ICommand
    {
        public Incidents Incidents { get; }
        public CreateIncidentsCommand(Incidents incidents) => Incidents = incidents;
    }
}