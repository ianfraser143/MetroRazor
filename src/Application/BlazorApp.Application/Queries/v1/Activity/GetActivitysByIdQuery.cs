using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetActivitysByIdQuery : IQuery<Activitys?>
    {
        public string Id { get; }
        public GetActivitysByIdQuery(string id) => Id = id;
    }
}


