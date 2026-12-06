// GetAreaStatusByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAreaStatusByIdQuery : IQuery<AreaStatus?>
    {
        public string Id { get; }
        public GetAreaStatusByIdQuery(string id) => Id = id;
    }
}