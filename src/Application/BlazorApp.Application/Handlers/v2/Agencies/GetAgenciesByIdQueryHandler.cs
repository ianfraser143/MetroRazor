using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAgenciesByIdQueryHandler : IQueryHandler<GetAgenciesByIdQuery, Agencies?>
    {
        private readonly IApplicationDbContext _context;
        public GetAgenciesByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Agencies?> HandleAsync(GetAgenciesByIdQuery query)
        {
            var filter = Builders<Agencies>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Agencies.Find(filter).FirstOrDefaultAsync();
        }
    }
}
