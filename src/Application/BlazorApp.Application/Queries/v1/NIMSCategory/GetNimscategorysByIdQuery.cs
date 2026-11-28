using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetNimscategorysByIdQuery : IQuery<Nimscategorys?>
    {
        public string Id { get; }
        public GetNimscategorysByIdQuery(string id) => Id = id;
    }
}


