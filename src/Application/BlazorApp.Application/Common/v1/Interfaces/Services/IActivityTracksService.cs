#nullable enable
using BlazorApp.Domain.Models.v1;

namespace BlazorApp.Application.Common.v1.Interfaces.Services
{
    public interface IActivityTracksService
    {
        List<ActivityTracks> Get();
        ActivityTracks? Get(string id);
        ActivityTracks Create(ActivityTracks activityTracks);
        void Update(string id, ActivityTracks updatedActivityTracks);
        void Delete(ActivityTracks activityTracksForDeletion);
        void Delete(string id);
    }
}

