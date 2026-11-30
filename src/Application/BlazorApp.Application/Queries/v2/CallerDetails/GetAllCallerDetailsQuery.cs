using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllCallerDetailsQuery : IQuery<List<CallerDetails>>
    {
        // No parameters needed for retrieving all records
    }
}

