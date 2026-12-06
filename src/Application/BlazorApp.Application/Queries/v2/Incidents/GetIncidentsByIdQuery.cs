// GetIncidentsByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetIncidentsByIdQuery : IQuery<Incidents?>
    {
        public string Id { get; }
        public GetIncidentsByIdQuery(string id) => Id = id;
    }
}