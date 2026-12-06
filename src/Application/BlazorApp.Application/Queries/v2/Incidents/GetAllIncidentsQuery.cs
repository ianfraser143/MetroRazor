// GetAllIncidentsQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllIncidentsQuery : IQuery<List<Incidents>>
    {
        // No parameters needed for retrieving all records
    }
}