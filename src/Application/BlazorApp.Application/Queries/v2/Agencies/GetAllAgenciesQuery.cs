// GetAllAgenciesQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllAgenciesQuery : IQuery<List<Agencies>>
    {
        // No parameters needed for retrieving all records
    }
}