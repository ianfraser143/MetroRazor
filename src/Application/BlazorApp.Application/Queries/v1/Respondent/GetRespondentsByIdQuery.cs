using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetRespondentsByIdQuery : IQuery<Respondents?>
    {
        public string Id { get; }
        public GetRespondentsByIdQuery(string id) => Id = id;
    }
}


