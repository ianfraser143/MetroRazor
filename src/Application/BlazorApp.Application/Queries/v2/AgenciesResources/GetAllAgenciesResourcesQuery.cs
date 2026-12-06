// GetAllAgenciesResourcesQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllAgenciesResourcesQuery : IQuery<List<AgenciesResources>>
    {
        // No parameters needed for retrieving all records
    }
}