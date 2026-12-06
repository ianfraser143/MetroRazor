// GetAllNFIRSQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllNFIRSQuery : IQuery<List<NFIRS>>
    {
        // No parameters needed for retrieving all records
    }
}