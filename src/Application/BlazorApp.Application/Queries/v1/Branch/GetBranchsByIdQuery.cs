using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetBranchsByIdQuery : IQuery<Branchs?>
    {
        public string Id { get; }
        public GetBranchsByIdQuery(string id) => Id = id;
    }
}


