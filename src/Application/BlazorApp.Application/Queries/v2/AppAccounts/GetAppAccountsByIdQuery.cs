// GetAppAccountsByIdQuery.cs
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Queries.v2
{
    public class GetAppAccountsByIdQuery : IQuery<AppAccounts?>
    {
        public string Id { get; }
        public GetAppAccountsByIdQuery(string id) => Id = id;
    }
}