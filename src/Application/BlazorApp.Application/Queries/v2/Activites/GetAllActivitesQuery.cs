// GetAllActivitesQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllActivitesQuery : IQuery<List<Activites>>
    {
        // No parameters needed for retrieving all records
    }
}