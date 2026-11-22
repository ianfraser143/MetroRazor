using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllBuildingTypesQuery : IQuery<List<BuildingTypes>>
    {
        // No parameters needed for retrieving all records
    }
}

