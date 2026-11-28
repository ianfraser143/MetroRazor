using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetActivityTracksByIdQuery : IQuery<ActivityTracks?>
    {
        public string Id { get; }
        public GetActivityTracksByIdQuery(string id) => Id = id;
    }
}


