using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetBuildingsByIdQuery : IQuery<Buildings?>
    {
        public string Id { get; }
        public GetBuildingsByIdQuery(string id) => Id = id;
    }
}


