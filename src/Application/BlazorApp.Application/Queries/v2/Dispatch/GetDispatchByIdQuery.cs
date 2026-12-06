// GetDispatchByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetDispatchByIdQuery : IQuery<Dispatch?>
    {
        public string Id { get; }
        public GetDispatchByIdQuery(string id) => Id = id;
    }
}