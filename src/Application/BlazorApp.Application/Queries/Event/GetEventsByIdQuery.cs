using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetEventsByIdQuery : IQuery<Events?>
    {
        public string Id { get; }
        public GetEventsByIdQuery(string id) => Id = id;
    }
}


