using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllEventsQuery : IQuery<List<Events>>
    {
        // No parameters needed for retrieving all records
    }
}

