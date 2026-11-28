using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Commands.v1
{
    public class UpdateActivityTracksCommand : ICommand
    {
        public ActivityTracks ActivityTracks { get; }
        public UpdateActivityTracksCommand(ActivityTracks activityTracks) => ActivityTracks = activityTracks;
    }
}


