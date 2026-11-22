using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAllBranchsQuery : IQuery<List<Branchs>>
    {
        // No parameters needed for retrieving all records
    }
}

