using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetSuitesByIdQuery : IQuery<Suites?>
    {
        public string Id { get; }
        public GetSuitesByIdQuery(string id) => Id = id;
    }
}


