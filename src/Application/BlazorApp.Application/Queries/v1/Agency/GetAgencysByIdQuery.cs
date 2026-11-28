using BlazorApp.Domain.Models.v1;
using LiteBus;

namespace BlazorApp.Application.Queries.v1
{
    public class GetAgencysByIdQuery : IQuery<Agencys?>
    {
        public string Id { get; }
        public GetAgencysByIdQuery(string id) => Id = id;
    }
}


