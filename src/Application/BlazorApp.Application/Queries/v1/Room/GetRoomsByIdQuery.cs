using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetRoomsByIdQuery : IQuery<Rooms?>
    {
        public string Id { get; }
        public GetRoomsByIdQuery(string id) => Id = id;
    }
}


