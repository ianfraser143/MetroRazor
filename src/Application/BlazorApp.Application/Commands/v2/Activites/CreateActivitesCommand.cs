using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Commands.v2
{
    public class CreateActivitesCommand : ICommand
    {
        public Activites Activites { get; }
        public CreateActivitesCommand(Activites activites) => Activites = activites;
    }
}