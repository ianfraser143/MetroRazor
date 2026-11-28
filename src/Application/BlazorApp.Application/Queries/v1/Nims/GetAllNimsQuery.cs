using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetAllNimsQuery : IQuery<List<Nims>>
    {
        // No parameters needed for retrieving all records
    }
}

