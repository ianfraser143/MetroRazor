using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetRoomsByIdQuery : IQuery<Rooms?>
    {
        public string Id { get; }
        public GetRoomsByIdQuery(string id) => Id = id;
    }
}


