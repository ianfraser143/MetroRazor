// GetAllStatusTrackerQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllStatusTrackerQuery : IQuery<List<StatusTracker>>
    {
        // No parameters needed for retrieving all records
    }
}