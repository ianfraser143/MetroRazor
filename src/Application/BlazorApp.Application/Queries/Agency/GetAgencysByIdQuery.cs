using BlazorApp.Web.Data.Models;
using LiteBus;

namespace BlazorApp.Application.Queries
{
    public class GetAgencysByIdQuery : IQuery<Agencys?>
    {
        public string Id { get; }
        public GetAgencysByIdQuery(string id) => Id = id;
    }
}


