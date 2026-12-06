using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class UpdateActivitesCommand : ICommand
    {
        public Activites Activites { get; }
        public UpdateActivitesCommand(Activites activites) => Activites = activites;
    }
}