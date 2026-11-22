using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetNimstypesByIdQuery : IQuery<Nimstypes?>
    {
        public string Id { get; }
        public GetNimstypesByIdQuery(string id) => Id = id;
    }
}


