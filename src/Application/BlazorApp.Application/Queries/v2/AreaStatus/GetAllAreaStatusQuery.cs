// GetAllAreaStatusQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllAreaStatusQuery : IQuery<List<AreaStatus>>
    {
        // No parameters needed for retrieving all records
    }
}