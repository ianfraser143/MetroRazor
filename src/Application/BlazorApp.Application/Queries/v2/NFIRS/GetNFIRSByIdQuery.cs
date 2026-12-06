// GetNFIRSByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetNFIRSByIdQuery : IQuery<NFIRS?>
    {
        public string Id { get; }
        public GetNFIRSByIdQuery(string id) => Id = id;
    }
}