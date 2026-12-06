// GetAllBuildingTypesQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllBuildingTypesQuery : IQuery<List<BuildingTypes>>
    {
        // No parameters needed for retrieving all records
    }
}