using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAgenciesResourcesByIdQueryHandler : IQueryHandler<GetAgenciesResourcesByIdQuery, AgenciesResources?>
    {
        private readonly IApplicationDbContext _context;
        public GetAgenciesResourcesByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<AgenciesResources?> HandleAsync(GetAgenciesResourcesByIdQuery query)
        {
            var filter = Builders<AgenciesResources>.Filter.Eq(n => n.Id, query.Id);
            return await _context.AgenciesResources.Find(filter).FirstOrDefaultAsync();
        }
    }
}
