// GetAgenciesResourcesByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAgenciesResourcesByIdQuery : IQuery<AgenciesResources?>
    {
        public string Id { get; }
        public GetAgenciesResourcesByIdQuery(string id) => Id = id;
    }
}