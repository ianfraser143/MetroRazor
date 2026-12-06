using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetStatusTrackerByIdQueryHandler : IQueryHandler<GetStatusTrackerByIdQuery, StatusTracker?>
    {
        private readonly IApplicationDbContext _context;
        public GetStatusTrackerByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<StatusTracker?> HandleAsync(GetStatusTrackerByIdQuery query)
        {
            var filter = Builders<StatusTracker>.Filter.Eq(n => n.Id, query.Id);
            return await _context.StatusTracker.Find(filter).FirstOrDefaultAsync();
        }
    }
}
