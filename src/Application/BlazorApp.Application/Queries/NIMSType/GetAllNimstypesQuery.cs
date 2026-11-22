using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllNimstypesQuery : IQuery<List<Nimstypes>>
    {
        // No parameters needed for retrieving all records
    }
}

