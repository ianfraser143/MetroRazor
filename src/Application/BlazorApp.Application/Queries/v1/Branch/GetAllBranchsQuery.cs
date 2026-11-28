using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetAllBranchsQuery : IQuery<List<Branchs>>
    {
        // No parameters needed for retrieving all records
    }
}

