// GetAllBuildingsQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllBuildingsQuery : IQuery<List<Buildings>>
    {
        // No parameters needed for retrieving all records
    }
}