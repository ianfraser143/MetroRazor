// GetStatusTrackerByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetStatusTrackerByIdQuery : IQuery<StatusTracker?>
    {
        public string Id { get; }
        public GetStatusTrackerByIdQuery(string id) => Id = id;
    }
}