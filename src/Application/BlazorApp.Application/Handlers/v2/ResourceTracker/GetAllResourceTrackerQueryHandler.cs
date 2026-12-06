using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Queries.v2;
using BlazorApp.Domain.Models.v2;
using LiteBus;

namespace BlazorApp.Application.Handlers.v2
{
    public class GetAllResourceTrackerQueryHandler : IQueryHandler<GetAllResourceTrackerQuery, List<ResourceTracker>>
    {
        private readonly IApplicationDbContext _context;
        public GetAllResourceTrackerQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<ResourceTracker>> HandleAsync(GetAllResourceTrackerQuery query)
        {
            // Reuse the existing method on the context
            return await _context.GetResourceTrackerRecordsAsync();
        }
    }
}
