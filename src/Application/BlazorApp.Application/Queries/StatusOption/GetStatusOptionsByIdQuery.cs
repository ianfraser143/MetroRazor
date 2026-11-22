using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetStatusOptionsByIdQuery : IQuery<StatusOptions?>
    {
        public string Id { get; }
        public GetStatusOptionsByIdQuery    (string id) => Id = id;
    }
}


