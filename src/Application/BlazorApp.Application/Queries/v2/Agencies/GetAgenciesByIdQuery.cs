// GetAgenciesByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAgenciesByIdQuery : IQuery<Agencies?>
    {
        public string Id { get; }
        public GetAgenciesByIdQuery(string id) => Id = id;
    }
}