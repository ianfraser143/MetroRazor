using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetEventsByIdQuery : IQuery<Events?>
    {
        public string Id { get; }
        public GetEventsByIdQuery(string id) => Id = id;
    }
}


