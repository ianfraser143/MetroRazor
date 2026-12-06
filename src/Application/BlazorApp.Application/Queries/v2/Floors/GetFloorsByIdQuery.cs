// GetFloorsByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetFloorsByIdQuery : IQuery<Floors?>
    {
        public string Id { get; }
        public GetFloorsByIdQuery(string id) => Id = id;
    }
}