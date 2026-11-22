using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetActivityTracksByIdQuery : IQuery<ActivityTracks?>
    {
        public string Id { get; }
        public GetActivityTracksByIdQuery(string id) => Id = id;
    }
}


