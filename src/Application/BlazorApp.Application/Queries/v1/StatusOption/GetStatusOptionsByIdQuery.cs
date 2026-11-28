using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetStatusOptionsByIdQuery : IQuery<StatusOptions?>
    {
        public string Id { get; }
        public GetStatusOptionsByIdQuery(string id) => Id = id;
    }
}


