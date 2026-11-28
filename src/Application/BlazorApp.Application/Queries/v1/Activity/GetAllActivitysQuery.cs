using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetAllActivitysQuery : IQuery<List<Activitys>>
    {
        // No parameters needed for retrieving all records
    }
}

