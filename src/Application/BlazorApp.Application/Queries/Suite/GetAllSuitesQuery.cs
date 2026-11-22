using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllSuitesQuery : IQuery<List<Suites>>
    {
        // No parameters needed for retrieving all records
    }
}

