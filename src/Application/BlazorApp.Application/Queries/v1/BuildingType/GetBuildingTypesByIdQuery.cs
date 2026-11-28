using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetBuildingTypesByIdQuery : IQuery<BuildingTypes?>
    {
        public string Id { get; }
        public GetBuildingTypesByIdQuery(string id) => Id = id;
    }
}


