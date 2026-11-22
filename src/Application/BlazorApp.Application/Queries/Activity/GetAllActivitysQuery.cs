using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllActivitysQuery : IQuery<List<Activitys>>
    {
        // No parameters needed for retrieving all records
    }
}

