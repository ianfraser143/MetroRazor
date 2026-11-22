using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetBuildingTypesByIdQuery : IQuery<BuildingTypes?>
    {
        public string Id { get; }
        public GetBuildingTypesByIdQuery(string id) => Id = id;
    }
}


