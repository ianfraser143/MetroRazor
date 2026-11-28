using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetNimstypesByIdQuery : IQuery<Nimstypes?>
    {
        public string Id { get; }
        public GetNimstypesByIdQuery(string id) => Id = id;
    }
}


