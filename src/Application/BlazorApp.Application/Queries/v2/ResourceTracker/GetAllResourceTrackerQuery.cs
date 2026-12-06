// GetAllResourceTrackerQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllResourceTrackerQuery : IQuery<List<ResourceTracker>>
    {
        // No parameters needed for retrieving all records
    }
}