using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetFloorsByIdQuery : IQuery<Floors?>
    {
        public string Id { get; }
        public GetFloorsByIdQuery(string id) => Id = id;
    }
}


