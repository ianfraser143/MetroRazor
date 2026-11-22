using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetNimscategorysByIdQuery : IQuery<Nimscategorys?>
    {
        public string Id { get; }
        public GetNimscategorysByIdQuery(string id) => Id = id;
    }
}


