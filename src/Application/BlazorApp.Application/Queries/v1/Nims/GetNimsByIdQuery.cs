using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetNimsByIdQuery : IQuery<Nims?>
    {
        public string Id { get; }
        public GetNimsByIdQuery(string id) => Id = id;
    }
}


