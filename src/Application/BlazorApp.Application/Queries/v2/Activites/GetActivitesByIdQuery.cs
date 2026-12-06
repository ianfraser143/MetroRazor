// GetActivitesByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetActivitesByIdQuery : IQuery<Activites?>
    {
        public string Id { get; }
        public GetActivitesByIdQuery(string id) => Id = id;
    }
}