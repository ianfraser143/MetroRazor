using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetFloorsByIdQuery : IQuery<Floors?>
    {
        public string Id { get; }
        public GetFloorsByIdQuery(string id) => Id = id;
    }
}


