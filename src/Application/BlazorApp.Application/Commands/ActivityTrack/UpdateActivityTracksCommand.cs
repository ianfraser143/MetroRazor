using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Commands
{
    public class UpdateActivityTracksCommand : ICommand
    {
        public ActivityTracks ActivityTracks { get; }
        public UpdateActivityTracksCommand(ActivityTracks activityTracks) => ActivityTracks = activityTracks;
    }
}


