using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetAllFloorsQuery : IQuery<List<Floors>>
    {
        // No parameters needed for retrieving all records
    }
}

