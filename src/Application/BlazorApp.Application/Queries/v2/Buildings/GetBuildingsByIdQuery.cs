// GetBuildingsByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetBuildingsByIdQuery : IQuery<Buildings?>
    {
        public string Id { get; }
        public GetBuildingsByIdQuery(string id) => Id = id;
    }
}