using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetBuildingsByIdQuery : IQuery<Buildings?>
    {
        public string Id { get; }
        public GetBuildingsByIdQuery(string id) => Id = id;
    }
}


