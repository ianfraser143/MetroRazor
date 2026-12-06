using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetIncidentsByIdQueryHandler : IQueryHandler<GetIncidentsByIdQuery, Incidents?>
    {
        private readonly IApplicationDbContext _context;
        public GetIncidentsByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<Incidents?> HandleAsync(GetIncidentsByIdQuery query)
        {
            var filter = Builders<Incidents>.Filter.Eq(n => n.Id, query.Id);
            return await _context.Incidents.Find(filter).FirstOrDefaultAsync();
        }
    }
}
