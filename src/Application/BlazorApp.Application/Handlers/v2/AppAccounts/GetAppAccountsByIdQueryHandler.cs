using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAppAccountsByIdQueryHandler : IQueryHandler<GetAppAccountsByIdQuery, AppAccounts?>
    {
        private readonly IApplicationDbContext _context;
        public GetAppAccountsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<AppAccounts?> HandleAsync(GetAppAccountsByIdQuery query)
        {
            var filter = Builders<AppAccounts>.Filter.Eq(n => n.Id, query.Id);
            return await _context.AppAccounts.Find(filter).FirstOrDefaultAsync();
        }
    }
}
