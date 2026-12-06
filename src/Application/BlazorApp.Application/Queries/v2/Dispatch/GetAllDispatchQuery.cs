// GetAllDispatchQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllDispatchQuery : IQuery<List<Dispatch>>
    {
        // No parameters needed for retrieving all records
    }
}