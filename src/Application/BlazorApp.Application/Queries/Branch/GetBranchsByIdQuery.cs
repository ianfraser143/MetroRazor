using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetBranchsByIdQuery : IQuery<Branchs?>
    {
        public string Id { get; }
        public GetBranchsByIdQuery(string id) => Id = id;
    }
}


