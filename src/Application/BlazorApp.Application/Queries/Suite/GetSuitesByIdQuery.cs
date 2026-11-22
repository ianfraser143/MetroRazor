using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetSuitesByIdQuery : IQuery<Suites?>
    {
        public string Id { get; }
        public GetSuitesByIdQuery(string id) => Id = id;
    }
}


