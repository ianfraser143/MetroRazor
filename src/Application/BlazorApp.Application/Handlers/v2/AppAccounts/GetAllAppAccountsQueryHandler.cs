using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllAppAccountsQueryHandler : IQueryHandler<GetAllAppAccountsQuery, List<AppAccounts>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllAppAccountsQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<AppAccounts>> HandleAsync(GetAllAppAccountsQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetAppAccountsRecordsAsync();
        }
    }
}
