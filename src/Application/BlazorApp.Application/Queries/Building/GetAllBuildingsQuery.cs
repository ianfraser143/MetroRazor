using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllBuildingsQuery : IQuery<List<Buildings>>
    {
        // No parameters needed for retrieving all records
    }
}

