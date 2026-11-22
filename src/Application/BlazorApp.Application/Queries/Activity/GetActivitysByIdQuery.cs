using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetActivitysByIdQuery : IQuery<Activitys?>
    {
        public string Id { get; }
        public GetActivitysByIdQuery(string id) => Id = id;
    }
}


