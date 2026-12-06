// GetResourceTrackerByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetResourceTrackerByIdQuery : IQuery<ResourceTracker?>
    {
        public string Id { get; }
        public GetResourceTrackerByIdQuery(string id) => Id = id;
    }
}