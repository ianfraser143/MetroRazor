using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Api.Commands
{
    public class CreateActivityTracksCommand : ICommand
    {
        public ActivityTracks ActivityTracks { get; }
        public CreateActivityTracksCommand(ActivityTracks activityTracks) => ActivityTracks = activityTracks;
    }
}


