using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;
using MongoDB.Driver;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetResourceTrackerByIdQueryHandler : IQueryHandler<GetResourceTrackerByIdQuery, ResourceTracker?>
    {
        private readonly IApplicationDbContext _context;
        public GetResourceTrackerByIdQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<ResourceTracker?> HandleAsync(GetResourceTrackerByIdQuery query)
        {
            var filter = Builders<ResourceTracker>.Filter.Eq(n => n.Id, query.Id);
            return await _context.ResourceTracker.Find(filter).FirstOrDefaultAsync();
        }
    }
}
