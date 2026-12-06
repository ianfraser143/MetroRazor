// GetAllAppAccountsQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAllAppAccountsQuery : IQuery<List<AppAccounts>>
    {
        // No parameters needed for retrieving all records
    }
}