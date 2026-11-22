using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetRespondentsByIdQuery : IQuery<Respondents?>
    {
        public string Id { get; }
        public GetRespondentsByIdQuery(string id) => Id = id;
    }
}


