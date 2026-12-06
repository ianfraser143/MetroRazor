// GetBuildingTypesByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetBuildingTypesByIdQuery : IQuery<BuildingTypes?>
    {
        public string Id { get; }
        public GetBuildingTypesByIdQuery(string id) => Id = id;
    }
}