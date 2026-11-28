using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class CreateActivityTracksCommand : ICommand
    {
        public ActivityTracks ActivityTracks { get; }
        public CreateActivityTracksCommand(ActivityTracks activityTracks) => ActivityTracks = activityTracks;
    }
}


