using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetAllBuildingsQuery : IQuery<List<Buildings>>
    {
        // No parameters needed for retrieving all records
    }
}

