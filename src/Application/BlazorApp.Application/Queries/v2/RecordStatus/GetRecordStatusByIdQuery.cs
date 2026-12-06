// GetRecordStatusByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetRecordStatusByIdQuery : IQuery<RecordStatus?>
    {
        public string Id { get; }
        public GetRecordStatusByIdQuery(string id) => Id = id;
    }
}