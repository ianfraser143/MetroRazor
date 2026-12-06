// GetRoomsByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetRoomsByIdQuery : IQuery<Rooms?>
    {
        public string Id { get; }
        public GetRoomsByIdQuery(string id) => Id = id;
    }
}