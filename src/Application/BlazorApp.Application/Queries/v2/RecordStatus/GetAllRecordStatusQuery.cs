// GetAllRecordStatusQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllRecordStatusQuery : IQuery<List<RecordStatus>>
    {
        // No parameters needed for retrieving all records
    }
}