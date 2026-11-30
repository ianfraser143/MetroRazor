using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetCallerDetailsByIdQuery : IQuery<CallerDetails?>
    {
        public string Id { get; }
        public GetCallerDetailsByIdQuery(string id) => Id = id;
    }
}


