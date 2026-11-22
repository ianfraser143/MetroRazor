using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllStatusOptionsQuery : IQuery<List<StatusOptions>>
    {
        // No parameters needed for retrieving all records
    }
}

